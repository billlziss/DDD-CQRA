using AuthService.Application.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AuthService.Infrastructure.Services;

/// <summary>
/// In-memory implementation of token blacklist service.
/// </summary>
public class TokenBlacklistService : ITokenBlacklistService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<TokenBlacklistService> _logger;

    private const string TokenPrefix = "blacklist:token:";
    private const string UserPrefix = "blacklist:user:";

    public TokenBlacklistService(IMemoryCache cache, ILogger<TokenBlacklistService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public Task BlacklistTokenAsync(string jti, DateTime expiresAt, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(jti))
            return Task.CompletedTask;

        var ttl = expiresAt - DateTime.UtcNow;
        if (ttl <= TimeSpan.Zero)
            return Task.CompletedTask; // Token already expired

        var cacheKey = $"{TokenPrefix}{jti}";
        _cache.Set(cacheKey, true, new MemoryCacheEntryOptions
        {
            AbsoluteExpiration = expiresAt
        });

        _logger.LogDebug("Blacklisted token {Jti} until {ExpiresAt}", jti, expiresAt);
        return Task.CompletedTask;
    }

    public Task<bool> IsBlacklistedAsync(string jti, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(jti))
            return Task.FromResult(false);

        var cacheKey = $"{TokenPrefix}{jti}";
        return Task.FromResult(_cache.TryGetValue(cacheKey, out _));
    }

    public Task BlacklistUserTokensAsync(int userId, DateTime before, CancellationToken ct = default)
    {
        var cacheKey = $"{UserPrefix}{userId}";

        // Store the timestamp - any token issued before this time is invalid
        _cache.Set(cacheKey, before, new MemoryCacheEntryOptions
        {
            // Keep for a reasonable time (e.g., access token lifetime + buffer)
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(2)
        });

        _logger.LogInformation("Blacklisted all tokens for user {UserId} issued before {Before}", userId, before);
        return Task.CompletedTask;
    }

    public Task<bool> IsUserBlacklistedAsync(int userId, DateTime issuedAt, CancellationToken ct = default)
    {
        var cacheKey = $"{UserPrefix}{userId}";

        if (_cache.TryGetValue(cacheKey, out DateTime blacklistTime))
        {
            // Token is blacklisted if it was issued before the blacklist timestamp
            return Task.FromResult(issuedAt < blacklistTime);
        }

        return Task.FromResult(false);
    }
}

