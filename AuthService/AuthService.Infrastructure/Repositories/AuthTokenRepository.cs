using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AuthService.Infrastructure.Repositories;

public class AuthTokenRepository : IAuthTokenRepository
{
    private readonly AuthDbContext _context;

    public AuthTokenRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task<AuthToken?> GetByIdAsync(AuthTokenId tokenId, CancellationToken ct = default)
    {
        return await _context.AuthTokens
            .FirstOrDefaultAsync(t => t.Id == tokenId, ct);
    }

    public async Task<AuthToken?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        // Note: UserRefreshTokens table doesn't have IsRevoked column
        // All tokens in UserRefreshTokens are considered active
        // Trim refresh token to handle any whitespace issues
        var trimmedToken = refreshToken?.Trim();
        if (string.IsNullOrEmpty(trimmedToken))
            return null;

        return await _context.AuthTokens
            .FirstOrDefaultAsync(t => t.RefreshToken == trimmedToken, ct);
    }

    public async Task<AuthToken?> GetByUserAndFingerprintAsync(UserId userId, string? fingerprint, ApiContext apiContext, CancellationToken ct = default)
    {
        // Note: UserRefreshTokens table doesn't have ApiContext or IsRevoked columns
        // Query only by UserId and Fingerprint (ApiContext is ignored, defaults to "parent" in code)
        return await _context.AuthTokens
            .FirstOrDefaultAsync(t =>
                t.UserId == userId.Value &&
                t.Fingerprint == fingerprint, ct);
    }

    public async Task<List<AuthToken>> GetActiveByUserIdAsync(UserId userId, ApiContext? apiContext = null, CancellationToken ct = default)
    {
        // Note: UserRefreshTokens table doesn't have ApiContext or IsRevoked columns
        // Query only by UserId (ApiContext filtering is ignored)
        // ApiContext filtering is not supported in UserRefreshTokens table
        // All tokens are returned regardless of ApiContext
        return await _context.AuthTokens
            .Where(t => t.UserId == userId.Value)
            .ToListAsync(ct);
    }

    public async Task<AuthToken> InsertAsync(AuthToken token, CancellationToken ct = default)
    {
        await _context.AuthTokens.AddAsync(token, ct);
        await _context.SaveChangesAsync(ct);
        return token;
    }

    public async Task UpdateAsync(AuthToken token, CancellationToken ct = default)
    {
        // Check if entity is already tracked
        var entry = _context.Entry(token);
        
        await _context.SaveChangesAsync(ct);
    }

    public async Task RevokeAllForUserAsync(UserId userId, ApiContext? apiContext = null, CancellationToken ct = default)
    {
        // Note: UserRefreshTokens table doesn't have IsRevoked or ApiContext columns
        // For now, we'll delete all tokens for the user (since we can't mark them as revoked)
        // TODO: Once UnifiedAuthTokens table is created via migration, use IsRevoked instead of deletion
        // ApiContext filtering is not supported in UserRefreshTokens table
        // All tokens for the user will be removed
        var tokens = await _context.AuthTokens
            .Where(t => t.UserId == userId.Value)
            .ToListAsync(ct);

        _context.AuthTokens.RemoveRange(tokens);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RevokeAsync(AuthTokenId tokenId, CancellationToken ct = default)
    {
        var token = await _context.AuthTokens
            .FirstOrDefaultAsync(t => t.Id == tokenId, ct);

        if (token != null)
        {
            // Note: IsRevoked property is ignored (doesn't exist in UserRefreshTokens table)
            // So we delete the token instead of marking it as revoked
            _context.AuthTokens.Remove(token);
            await _context.SaveChangesAsync(ct);
        }
    }
}

