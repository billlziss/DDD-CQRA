using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AuthService.Application.Configuration;
using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Application.Services;

public class TokenService : ITokenService
{
    private readonly JwtConfig _config;
    private readonly SymmetricSecurityKey _key;
    private readonly JsonWebTokenHandler _tokenHandler;
    private readonly IAuthTokenRepository _tokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITokenBlacklistService _blacklistService;
    private readonly ILogger<TokenService> _logger;

    public TokenService(
        IOptions<JwtConfig> config,
        IAuthTokenRepository tokenRepository,
        IUserRepository userRepository,
        ITokenBlacklistService blacklistService,
        ILogger<TokenService> logger)
    {
        _config = config.Value;
        _key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_config.Key));
        _tokenHandler = new JsonWebTokenHandler();
        _tokenRepository = tokenRepository;
        _userRepository = userRepository;
        _blacklistService = blacklistService;
        _logger = logger;
    }

    public async Task<TokenCreatedResult> GenerateTokensAsync(User user, IList<string> roles, string? fingerprint, ApiContext apiContext, AuthToken? existingRefreshToken = null)
    {
        var timeNow = DateTime.UtcNow;
        var expiresAtDateTime = timeNow.AddMinutes(_config.AccessLifetime);
        var jti = Guid.NewGuid().ToString("N");

        // Build claims with jti for blacklisting support
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, jti),
            new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(timeNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new(AuthConstants.IdClaimName, user.Id.ToString()),
            new(AuthConstants.UsernameClaimName, user.UserName ?? user.Email ?? string.Empty),
            new(AuthConstants.ApiContextClaimName, apiContext.Value),
            new(AuthConstants.SuperAuthorizedAccountClaimName, (user.IsSuperAuthorizedAccount ?? false).ToString()),
            new(AuthConstants.ConfigurationIdClaimName, user.ConfigurationId?.ToString() ?? "0"),
            new(AuthConstants.IsParentSiteUserClaimName, user.IsParentSiteUser.ToString())
        };

        // Add roles
        foreach (var role in roles)
        {
            claims.Add(new Claim(AuthConstants.RoleClaimName, role));
        }

        // Add email if available
        if (!string.IsNullOrEmpty(user.Email))
        {
            claims.Add(new Claim(ClaimTypes.Email, user.Email));
        }

        // Generate access token using SecurityTokenDescriptor (modern .NET 8 approach)
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = _config.Issuer,
            Audience = _config.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = timeNow,
            Expires = expiresAtDateTime,
            SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature)
        };

        var accessToken = _tokenHandler.CreateToken(tokenDescriptor);

        // Generate refresh token (with rotation throttling to match datum_api behavior)
        var refreshToken = GenerateRefreshTokenString();

        // If an existing refresh token is provided (during refresh flow), use it directly
        // This prevents EF Core tracking conflicts where searching by fingerprint might find a different instance
        AuthToken? tokenToUpdate = existingRefreshToken;

        // If no token provided, check for existing token with same fingerprint (during login flow)
        if (tokenToUpdate == null)
        {
            var userId = UserId.From(user.Id);
            tokenToUpdate = await _tokenRepository.GetByUserAndFingerprintAsync(userId, fingerprint, apiContext);
        }

        if (tokenToUpdate != null)
        {
            // Match datum_api behavior: reuse refresh token if refreshed within 2 minutes
            // This prevents refresh token rotation spam while maintaining security
            var timeSinceLastRefresh = DateTime.UtcNow - (tokenToUpdate.LastRefreshedAt ?? tokenToUpdate.CreatedAt);
            if (timeSinceLastRefresh.TotalMinutes < AuthConstants.RefreshThrottleMinutes)
            {
                // Reuse existing refresh token (datum_api behavior)
                refreshToken = tokenToUpdate.RefreshToken;
            }
            tokenToUpdate.Refresh(refreshToken, _config.RefreshLifetimeDays);
            await _tokenRepository.UpdateAsync(tokenToUpdate);
            
            refreshToken = tokenToUpdate.RefreshToken;

        }
        else
        {
            // Create new token record
            var tokenRecord = AuthToken.Create(
                user.Id,
                refreshToken,
                fingerprint,
                apiContext,
                user.ConfigurationId,
                _config.RefreshLifetimeDays);
            
            try
            {
                await _tokenRepository.InsertAsync(tokenRecord);
                _logger.LogInformation("Refresh token saved successfully for user {UserId}, fingerprint: {Fingerprint}", 
                    user.Id, fingerprint ?? "null");
                
                // Use the token value from the entity after insert
                refreshToken = tokenRecord.RefreshToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save refresh token for user {UserId}, fingerprint: {Fingerprint}", 
                    user.Id, fingerprint ?? "null");
                throw; // Re-throw to propagate the error
            }
        }

        // Return minimal token data per CQRS - no UserInfo
        return new TokenCreatedResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            ExpiresAt = expiresAtDateTime
        };
    }

    public async Task<AuthResult<TokenCreatedResult>> RefreshTokensAsync(string refreshToken, string accessToken, string? fingerprint)
    {
        // Trim refresh token to handle any whitespace issues
        refreshToken = refreshToken?.Trim();
        if (string.IsNullOrEmpty(refreshToken))
        {
            _logger.LogWarning("Refresh token is empty");
            return AuthResult<TokenCreatedResult>.Fail(AuthConstants.RefreshTokenInvalidError);
        }

        // Decode the access token (without lifetime validation)
        var (principal, jwtToken) = DecodeJwtToken(accessToken);

        if (jwtToken == null)
        {
            return AuthResult<TokenCreatedResult>.Fail(AuthConstants.InvalidTokenError);
        }

        // Check if token is blacklisted
        var jti = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;
        if (!string.IsNullOrEmpty(jti) && await _blacklistService.IsBlacklistedAsync(jti))
        {
            _logger.LogWarning("Attempted to use blacklisted token: {Jti}", jti);
            return AuthResult<TokenCreatedResult>.Unauthorized(AuthConstants.InvalidTokenError);
        }

        // Get user ID from token
        var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == AuthConstants.IdClaimName);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userIdValue))
        {
            return AuthResult<TokenCreatedResult>.Fail(AuthConstants.InvalidTokenError);
        }

        // Check user-level blacklist
        var iatClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Iat);
        if (iatClaim != null && long.TryParse(iatClaim.Value, out long iatSeconds))
        {
            var issuedAt = DateTimeOffset.FromUnixTimeSeconds(iatSeconds).UtcDateTime;
            if (await _blacklistService.IsUserBlacklistedAsync(userIdValue, issuedAt))
            {
                _logger.LogWarning("Token issued before user logout for user: {UserId}", userIdValue);
                return AuthResult<TokenCreatedResult>.Unauthorized(AuthConstants.InvalidTokenError);
            }
        }

        var userId = UserId.From(userIdValue);

        // Verify refresh token exists and is valid
        var tokenRecord = await _tokenRepository.GetByRefreshTokenAsync(refreshToken);
        if (tokenRecord == null)
        {
            _logger.LogWarning("Refresh token not found");
            return AuthResult<TokenCreatedResult>.Fail(AuthConstants.RefreshTokenInvalidError);
        }

        // Verify token belongs to user
        if (tokenRecord.UserId != userIdValue)
        {
            _logger.LogWarning("Refresh token user mismatch: expected {ExpectedUserId}, got {ActualUserId}",
                tokenRecord.UserId, userIdValue);
            return AuthResult<TokenCreatedResult>.Fail(AuthConstants.InvalidTokenError);
        }

        // Verify fingerprint matches
        if (!tokenRecord.MatchesFingerprint(fingerprint))
        {
            _logger.LogWarning("Fingerprint mismatch for user {UserId}", userIdValue);
            return AuthResult<TokenCreatedResult>.Fail(AuthConstants.InvalidTokenError);
        }

        // Check if refresh token expired
        // Since ExpiresAt is not persisted in database, calculate expiration from LastRefreshedAt + RefreshLifetimeDays
        if (tokenRecord.IsExpiredWithLifetime(_config.RefreshLifetimeDays))
        {
            _logger.LogWarning("Refresh token expired for user {UserId}", userIdValue);
            return AuthResult<TokenCreatedResult>.Fail(AuthConstants.TokenExpiredError);
        }

        // Get user
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return AuthResult<TokenCreatedResult>.NotFound(AuthConstants.UserNotFoundError);
        }

        // Check user status
        if (!user.CanLogin)
        {
            return AuthResult<TokenCreatedResult>.Unauthorized(AuthConstants.UserLockedError);
        }

        // Get roles
        var roles = await _userRepository.GetRolesAsync(user);

        // Generate new tokens (with rotation) - returns minimal data
        // IMPORTANT: Pass tokenRecord directly to avoid EF Core tracking conflicts
        // This ensures we update the exact token that was validated, not a different instance
        var response = await GenerateTokensAsync(user, roles, fingerprint, tokenRecord.ApiContext, tokenRecord);

        _logger.LogDebug("Tokens refreshed for user {UserId}", userIdValue);
        return AuthResult<TokenCreatedResult>.Ok(response);
    }

    public async Task RevokeRefreshTokenAsync(UserId userId, string? fingerprint, ApiContext? apiContext)
    {
        // Blacklist all existing tokens for the user
        await _blacklistService.BlacklistUserTokensAsync(userId.Value, DateTime.UtcNow);

        if (!string.IsNullOrEmpty(fingerprint) && apiContext != null)
        {
            var token = await _tokenRepository.GetByUserAndFingerprintAsync(userId, fingerprint, apiContext);
            if (token != null)
            {
                await _tokenRepository.RevokeAsync(token.Id);
            }
        }
        else
        {
            await _tokenRepository.RevokeAllForUserAsync(userId, apiContext);
        }

        _logger.LogInformation("Refresh tokens revoked for user {UserId}", userId.Value);
    }

    /// <summary>
    /// Validates a JWT token including expiration check.
    /// Used by the validate endpoint to check if a token is valid and not expired.
    /// This method is independent of DecodeJwtToken which allows expired tokens for refresh flow.
    /// </summary>
    public async Task<ValidateTokenResponse> ValidateTokenAsync(string accessToken)
    {
        try
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _config.Issuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _key,
                ValidateLifetime = true, // Enable lifetime validation - expired tokens are rejected
                ValidAudience = _config.Audience,
                ValidateAudience = true, // Enable audience validation for consistency with JWT Bearer middleware
                ClockSkew = TimeSpan.FromMinutes(_config.ClockSkew)
            };

            // Use JsonWebTokenHandler.ValidateTokenAsync (modern .NET 8 approach)
            var validationResult = _tokenHandler.ValidateTokenAsync(accessToken, validationParameters).GetAwaiter().GetResult();

            if (!validationResult.IsValid)
            {
                if (validationResult.Exception is SecurityTokenExpiredException)
                {
                    return new ValidateTokenResponse { IsValid = false, Error = AuthConstants.TokenExpiredError };
                }
                _logger.LogWarning(validationResult.Exception, "Token validation failed: {Message}", validationResult.Exception?.Message);
                return new ValidateTokenResponse { IsValid = false, Error = AuthConstants.InvalidTokenError };
            }

            var jwtToken = validationResult.SecurityToken as JsonWebToken;
            if (jwtToken == null)
            {
                return new ValidateTokenResponse { IsValid = false, Error = AuthConstants.InvalidTokenError };
            }

            // Check blacklist asynchronously
            var jti = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;
            if (!string.IsNullOrEmpty(jti))
            {
                var isBlacklisted = await _blacklistService.IsBlacklistedAsync(jti);
                if (isBlacklisted)
                {
                    return new ValidateTokenResponse { IsValid = false, Error = AuthConstants.InvalidTokenError };
                }
            }

            // Extract user info from claims
            var userInfo = ExtractUserInfoFromClaims(jwtToken.Claims);

            return new ValidateTokenResponse
            {
                IsValid = true,
                User = userInfo
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during token validation");
            return new ValidateTokenResponse { IsValid = false, Error = AuthConstants.InvalidTokenError };
        }
    }

    public int? GetUserIdFromToken(string accessToken)
    {
        try
        {
            var (_, jwtToken) = DecodeJwtToken(accessToken);
            var userIdClaim = jwtToken?.Claims.FirstOrDefault(c => c.Type == AuthConstants.IdClaimName);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get user ID from token");
        }
        return null;
    }

    /// <summary>
    /// Decodes a JWT token without lifetime validation.
    /// This method is used for refresh flow where expired access tokens are acceptable.
    /// For token validation (including expiration check), use ValidateTokenAsync instead.
    /// </summary>
    private (ClaimsPrincipal?, JsonWebToken?) DecodeJwtToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return (null, null);
        }

        try
        {
            // For refresh flow, we need to allow expired tokens
            // Read token first to get claims, then validate signature/issuer without lifetime check
            var jsonWebToken = _tokenHandler.ReadJsonWebToken(token);
            
            // Verify signature and issuer without lifetime validation
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _config.Issuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _key,
                ValidAudience = _config.Audience,
                ValidateAudience = true,
                ValidateLifetime = false, // Allow expired tokens for refresh
                ClockSkew = TimeSpan.FromMinutes(_config.ClockSkew)
            };

            var validationResult = _tokenHandler.ValidateTokenAsync(token, validationParameters).GetAwaiter().GetResult();

            // Even with ValidateLifetime = false, if token is severely expired, validation might fail
            // So check if the only issue is expiration, and if so, still allow it for refresh
            if (!validationResult.IsValid)
            {
                // If the exception is SecurityTokenExpiredException or token is expired, still allow it (refresh flow)
                // Only reject if it's a different validation error (signature, issuer, etc.)
                if (validationResult.Exception is SecurityTokenExpiredException)
                {
                    // Token is expired but signature/issuer are valid - allow it for refresh
                    // Create ClaimsPrincipal from the read token's claims
                    var claims = jsonWebToken.Claims;
                    var identity = new ClaimsIdentity(claims, "JWT");
                    var expiredPrincipal = new ClaimsPrincipal(identity);
                    return (expiredPrincipal, jsonWebToken);
                }
                
                // For other validation errors (signature, issuer, etc.), reject
                _logger.LogWarning(validationResult.Exception, "Failed to decode JWT token: {Message}", validationResult.Exception?.Message);
                return (null, null);
            }

            // Token is valid (including lifetime) - use validation result
            var principal = new ClaimsPrincipal(validationResult.ClaimsIdentity);
            return (principal, validationResult.SecurityToken as JsonWebToken);
        }
        catch (SecurityTokenExpiredException)
        {
            // Token is expired - read without validation and manually verify signature/issuer
            try
            {
                var jsonWebToken = _tokenHandler.ReadJsonWebToken(token);
                
                // Manually verify signature and issuer by attempting validation with lifetime disabled
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = _config.Issuer,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = _key,
                    ValidAudience = _config.Audience,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ClockSkew = TimeSpan.Zero // Use zero clock skew for strict validation
                };

                var validationResult = _tokenHandler.ValidateTokenAsync(token, validationParameters).GetAwaiter().GetResult();
                
                // Only accept if validation passed OR if the only issue was expiration
                if (!validationResult.IsValid && validationResult.Exception is not SecurityTokenExpiredException)
                {
                    // Reject if signature/issuer validation fails
                    _logger.LogWarning(validationResult.Exception, "Token signature/issuer validation failed: {Message}", validationResult.Exception?.Message);
                    return (null, null);
                }

                // Create ClaimsPrincipal from token claims (expired but signature/issuer valid)
                var claims = jsonWebToken.Claims;
                var identity = new ClaimsIdentity(claims, "JWT");
                var expiredTokenPrincipal = new ClaimsPrincipal(identity);
                return (expiredTokenPrincipal, jsonWebToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to decode expired token");
                return (null, null);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error decoding JWT token");
            return (null, null);
        }
    }

    private static UserInfo ExtractUserInfoFromClaims(IEnumerable<Claim> claims)
    {
        var claimsList = claims.ToList();

        return new UserInfo
        {
            Id = int.TryParse(claimsList.FirstOrDefault(c => c.Type == AuthConstants.IdClaimName)?.Value, out int id) ? id : 0,
            Email = claimsList.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value ?? string.Empty,
            Roles = claimsList.Where(c => c.Type == AuthConstants.RoleClaimName).Select(c => c.Value).ToList(),
            IsSuperAuthorizedAccount = bool.TryParse(claimsList.FirstOrDefault(c => c.Type == AuthConstants.SuperAuthorizedAccountClaimName)?.Value, out bool isSuperAuth) && isSuperAuth,
            ConfigurationId = int.TryParse(claimsList.FirstOrDefault(c => c.Type == AuthConstants.ConfigurationIdClaimName)?.Value, out int configId) && configId > 0 ? configId : null,
            IsParentSiteUser = bool.TryParse(claimsList.FirstOrDefault(c => c.Type == AuthConstants.IsParentSiteUserClaimName)?.Value, out bool isParent) && isParent
        };
    }

    private static string GenerateRefreshTokenString()
    {
        var randomNumber = new byte[AuthConstants.DefaultRefreshTokenLength];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}

