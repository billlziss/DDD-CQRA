using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Datum.Shared.Caching;

/// <summary>
/// IMemoryCache-based implementation of ICacheService.
/// Provides thread-safe caching with protection against thundering herd problem.
/// </summary>
public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<MemoryCacheService>? _logger;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _semaphores = new();

    public MemoryCacheService(IMemoryCache memoryCache, ILogger<MemoryCacheService>? logger = null)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<T?> GetOrCreateAsync<T>(
        string key,
        Func<ICacheEntry, Task<T?>> factory,
        TimeSpan? expiration = null,
        CancellationToken ct = default) where T : class?
    {
        // Check cache first
        if (_memoryCache.TryGetValue(key, out T? cachedValue))
        {
            return cachedValue;
        }

        // Use per-key semaphore to prevent thundering herd
        // Only one request per key will call the factory, others will wait
        var semaphore = _semaphores.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));

        await semaphore.WaitAsync(ct);
        try
        {
            // Double-check pattern: another thread might have populated the cache
            if (_memoryCache.TryGetValue(key, out cachedValue))
            {
                return cachedValue;
            }

            // Call factory and cache the result
            var cacheEntryWrapper = new CacheEntryWrapper();
            var value = await factory(cacheEntryWrapper);

            if (value != null)
            {
                var options = new MemoryCacheEntryOptions();
                var expirationTime = expiration ??
                    (cacheEntryWrapper.HasExpiration ? cacheEntryWrapper.Expiration : TimeSpan.FromMinutes(5));
                options.AbsoluteExpirationRelativeToNow = expirationTime;

                _memoryCache.Set(key, value, options);
            }

            return value;
        }
        finally
        {
            semaphore.Release();
            // Clean up semaphore if no longer needed (optional optimization)
            _semaphores.TryRemove(key, out _);
        }
    }

    public void Remove(string key)
    {
        _memoryCache.Remove(key);
    }

    public void Set<T>(string key, T value, TimeSpan? expiration = null) where T : class?
    {
        var options = new MemoryCacheEntryOptions();
        if (expiration.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = expiration.Value;
        }
        _memoryCache.Set(key, value, options);
    }

    public bool TryGetValue<T>(string key, out T? value) where T : class?
    {
        return _memoryCache.TryGetValue(key, out value);
    }

    private class CacheEntryWrapper : ICacheEntry
    {
        public bool HasExpiration { get; private set; }
        public TimeSpan Expiration { get; private set; }

        public void SetAbsoluteExpiration(TimeSpan relative)
        {
            HasExpiration = true;
            Expiration = relative;
        }
    }
}

