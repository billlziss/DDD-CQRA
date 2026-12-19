using AuthService.Application.Models;
using AuthService.Domain.Entities;
using AuthService.Domain.ValueObjects;

namespace AuthService.Application.Services;

public interface ITokenService
{
    /// <summary>
    /// Generates access and refresh tokens for a user.
    /// Returns minimal token data per CQRS - no user info included.
    /// </summary>
    /// <param name="existingRefreshToken">Optional existing refresh token to update (used during refresh flow to avoid EF Core tracking conflicts).</param>
    Task<TokenCreatedResult> GenerateTokensAsync(User user, IList<string> roles, string? fingerprint, ApiContext apiContext, AuthToken? existingRefreshToken = null);

    /// <summary>
    /// Refreshes tokens using a valid refresh token.
    /// Returns minimal token data per CQRS - no user info included.
    /// </summary>
    Task<AuthResult<TokenCreatedResult>> RefreshTokensAsync(string refreshToken, string accessToken, string? fingerprint);

    Task RevokeRefreshTokenAsync(UserId userId, string? fingerprint, ApiContext? apiContext);
    Task<ValidateTokenResponse> ValidateTokenAsync(string accessToken);
    int? GetUserIdFromToken(string accessToken);
}

