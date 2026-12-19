using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Datum.Shared.Api.Authentication;

/// <summary>
/// ASP.NET Core authentication handler for JWT Bearer tokens.
/// Validates JWT tokens by calling AuthService's /api/auth/validate endpoint.
/// This maintains proper microservice boundaries - AuthService is the authority for JWT tokens.
/// </summary>
public class JwtBearerAuthenticationHandler : AuthenticationHandler<JwtBearerAuthenticationOptions>
{
    private readonly HttpClient _httpClient;
    private const string AuthorizationHeaderName = "Authorization";
    private const string BearerSchemePrefix = "Bearer ";

    public JwtBearerAuthenticationHandler(
        IOptionsMonitor<JwtBearerAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IHttpClientFactory httpClientFactory)
        : base(options, logger, encoder)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(JwtBearerAuthenticationHandler));
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var token = ExtractBearerTokenFromHeaders();

        if (string.IsNullOrWhiteSpace(token))
        {
            return AuthenticateResult.NoResult();
        }

        try
        {
            var request = new { AccessToken = token };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/validate", request, Context.RequestAborted);

            if (!response.IsSuccessStatusCode)
            {
                Logger.LogWarning("JWT token validation failed with status {StatusCode}", response.StatusCode);
                return AuthenticateResult.Fail("Invalid or expired token");
            }

            var validationResult = await response.Content.ReadFromJsonAsync<ValidateTokenResponse>(
                cancellationToken: Context.RequestAborted);

            if (validationResult == null || !validationResult.IsValid || validationResult.User == null)
            {
                Logger.LogWarning("JWT token validation failed: {Error}", validationResult?.Error ?? "Invalid token");
                return AuthenticateResult.Fail(validationResult?.Error ?? "Invalid token");
            }

            var user = validationResult.User;

            var claims = new List<Claim>
            {
                new Claim("id", user.Id.ToString()),
                new Claim("UserId", user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim("AuthenticationType", "JwtBearer")
            };

            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                claims.Add(new Claim(ClaimTypes.Name, user.Email));
                claims.Add(new Claim(ClaimTypes.Email, user.Email));
            }

            if (user.Roles != null && user.Roles.Any())
            {
                foreach (var role in user.Roles)
                {
                    claims.Add(new Claim("role", role));
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            if (user.ConfigurationId.HasValue)
            {
                claims.Add(new Claim("sessionconfigurationid", user.ConfigurationId.Value.ToString()));
            }

            claims.Add(new Claim("superauthorizedaccount", user.IsSuperAuthorizedAccount.ToString().ToLowerInvariant()));
            claims.Add(new Claim("sessionisparentsiteuser", user.IsParentSiteUser.ToString().ToLowerInvariant()));

            var identity = new ClaimsIdentity(claims, JwtBearerAuthenticationOptions.DefaultScheme);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, JwtBearerAuthenticationOptions.DefaultScheme);

            Logger.LogDebug("JWT Bearer authentication successful for user {UserId}", user.Id);

            return AuthenticateResult.Success(ticket);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during JWT Bearer authentication");
            return AuthenticateResult.Fail("An error occurred during authentication");
        }
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers["WWW-Authenticate"] = $"{Scheme.Name} realm=\"{Options.Realm}\"";
        await base.HandleChallengeAsync(properties);
    }

    private string? ExtractBearerTokenFromHeaders()
    {
        if (Request.Headers.TryGetValue(AuthorizationHeaderName, out var authHeaderValue))
        {
            var authHeader = authHeaderValue.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader) &&
                authHeader.StartsWith(BearerSchemePrefix, StringComparison.OrdinalIgnoreCase))
            {
                return authHeader.Substring(BearerSchemePrefix.Length).Trim();
            }
        }

        return null;
    }
}

/// <summary>
/// Response model from AuthService's /api/auth/validate endpoint.
/// </summary>
internal class ValidateTokenResponse
{
    public bool IsValid { get; set; }
    public JwtUserInfo? User { get; set; }
    public string? Error { get; set; }
}

/// <summary>
/// User information from AuthService token validation.
/// </summary>
internal class JwtUserInfo
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
    public bool IsSuperAuthorizedAccount { get; set; }
    public int? ConfigurationId { get; set; }
    public bool IsParentSiteUser { get; set; }
}

/// <summary>
/// Options for JWT Bearer authentication via AuthService.
/// </summary>
public class JwtBearerAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string DefaultScheme = "Bearer";
    public string Scheme => DefaultScheme;
    public string Realm { get; set; } = "API";

    /// <summary>
    /// Base URL of the AuthService (e.g., "https://authservice.example.com").
    /// </summary>
    public string AuthServiceBaseUrl { get; set; } = string.Empty;
}

/// <summary>
/// Extension methods for adding JWT Bearer authentication via AuthService.
/// </summary>
public static class JwtBearerAuthenticationExtensions
{
    public static AuthenticationBuilder AddJwtBearerViaAuthService(
        this AuthenticationBuilder builder,
        Action<JwtBearerAuthenticationOptions>? configureOptions = null)
    {
        return builder.AddScheme<JwtBearerAuthenticationOptions, JwtBearerAuthenticationHandler>(
            JwtBearerAuthenticationOptions.DefaultScheme,
            configureOptions);
    }
}
