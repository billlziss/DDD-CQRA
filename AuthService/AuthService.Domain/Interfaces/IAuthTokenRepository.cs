using AuthService.Domain.Entities;
using AuthService.Domain.ValueObjects;

namespace AuthService.Domain.Interfaces;

public interface IAuthTokenRepository
{
    Task<AuthToken?> GetByIdAsync(AuthTokenId tokenId, CancellationToken ct = default);
    Task<AuthToken?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task<AuthToken?> GetByUserAndFingerprintAsync(UserId userId, string? fingerprint, ApiContext apiContext, CancellationToken ct = default);
    Task<List<AuthToken>> GetActiveByUserIdAsync(UserId userId, ApiContext? apiContext = null, CancellationToken ct = default);
    Task<AuthToken> InsertAsync(AuthToken token, CancellationToken ct = default);
    Task UpdateAsync(AuthToken token, CancellationToken ct = default);
    Task RevokeAllForUserAsync(UserId userId, ApiContext? apiContext = null, CancellationToken ct = default);
    Task RevokeAsync(AuthTokenId tokenId, CancellationToken ct = default);
}

