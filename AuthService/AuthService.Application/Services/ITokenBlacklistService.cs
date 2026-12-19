namespace AuthService.Application.Services;

/// <summary>
/// Service for managing blacklisted access tokens.
/// Used to immediately invalidate access tokens on logout before they expire.
/// </summary>
public interface ITokenBlacklistService
{
    /// <summary>
    /// Blacklists an access token until its expiration time.
    /// </summary>
    /// <param name="jti">The JWT token ID (jti claim)</param>
    /// <param name="expiresAt">When the token expires (blacklist entry will be removed after)</param>
    Task BlacklistTokenAsync(string jti, DateTime expiresAt, CancellationToken ct = default);

    /// <summary>
    /// Checks if a token is blacklisted.
    /// </summary>
    /// <param name="jti">The JWT token ID (jti claim)</param>
    /// <returns>True if the token is blacklisted</returns>
    Task<bool> IsBlacklistedAsync(string jti, CancellationToken ct = default);

    /// <summary>
    /// Blacklists all tokens for a user (for logout all sessions).
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <param name="before">Blacklist all tokens issued before this time</param>
    Task BlacklistUserTokensAsync(int userId, DateTime before, CancellationToken ct = default);

    /// <summary>
    /// Checks if any token for the user issued before the specified time is blacklisted.
    /// </summary>
    Task<bool> IsUserBlacklistedAsync(int userId, DateTime issuedAt, CancellationToken ct = default);
}

