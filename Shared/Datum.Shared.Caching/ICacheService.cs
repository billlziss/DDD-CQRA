namespace Datum.Shared.Caching;

/// <summary>
/// Abstraction for caching operations.
/// This interface allows Application layer to use caching without depending on Infrastructure implementations.
/// </summary>
public interface ICacheService
{
    Task<T?> GetOrCreateAsync<T>(
        string key,
        Func<ICacheEntry, Task<T?>> factory,
        TimeSpan? expiration = null,
        CancellationToken ct = default) where T : class?;

    void Remove(string key);
    void Set<T>(string key, T value, TimeSpan? expiration = null) where T : class?;
    bool TryGetValue<T>(string key, out T? value) where T : class?;
}

/// <summary>
/// Represents a cache entry for configuration.
/// </summary>
public interface ICacheEntry
{
    void SetAbsoluteExpiration(TimeSpan relative);
}

