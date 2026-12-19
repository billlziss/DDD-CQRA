using ApiKeyService.Application.Models.Auth;
using ApiKeyService.Application.Services;
using Datum.Shared.Caching;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace ApiKeyService.Infrastructure.Services;

/// <summary>
/// Cache for API key validation results using shared ICacheService.
/// Provides thread-safe caching with explicit invalidation support.
/// </summary>
public class ApiKeyValidationCache : IApiKeyValidationCache, IDisposable
{
    private readonly ICacheService _cacheService;
    private readonly ConcurrentDictionary<int, string> _apiKeyIdToHashMap;
    private readonly ILogger<ApiKeyValidationCache> _logger;
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);

    public ApiKeyValidationCache(ICacheService cacheService, ILogger<ApiKeyValidationCache> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
        _apiKeyIdToHashMap = new ConcurrentDictionary<int, string>();
    }

    public bool TryGetValidationResult(string keyHash, out ApiKeyValidationResult? result)
    {
        return _cacheService.TryGetValue<ApiKeyValidationResult>(keyHash, out result);
    }

    public void SetValidationResult(string keyHash, int apiKeyId, ApiKeyValidationResult result)
    {
        _cacheService.Set(keyHash, result, CacheExpiration);
        _apiKeyIdToHashMap[apiKeyId] = keyHash;
    }

    public void InvalidateByApiKeyId(int apiKeyId)
    {
        if (_apiKeyIdToHashMap.TryRemove(apiKeyId, out var keyHash))
        {
            _cacheService.Remove(keyHash);
            _logger.LogDebug("Invalidated validation cache for API key {ApiKeyId}", apiKeyId);
        }
    }

    public void Remove(string keyHash)
    {
        _cacheService.Remove(keyHash);
    }

    public void Dispose()
    {
        // ICacheService doesn't require disposal (it's a shared service)
        // No cleanup needed
    }
}
