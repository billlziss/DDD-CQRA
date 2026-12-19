using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Caching;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Infrastructure.Services;

/// <summary>
/// Caching decorator for IEndpointScopeMappingRepository.
/// Caches the GetActiveAsync result to minimize database queries.
/// All other repository methods delegate directly to the underlying repository.
/// </summary>
public class CachedEndpointScopeMappingRepository : IEndpointScopeMappingRepository
{
    private readonly IEndpointScopeMappingRepository _repository;
    private readonly ICacheService _cache;
    private readonly ILogger<CachedEndpointScopeMappingRepository> _logger;

    private const string CACHE_KEY_ALL_MAPPINGS = "EndpointScopeMappings_All";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(60);

    public CachedEndpointScopeMappingRepository(
        IEndpointScopeMappingRepository repository,
        ICacheService cache,
        ILogger<CachedEndpointScopeMappingRepository> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    public Task<EndpointScopeMapping?> GetByIdAsync(EndpointMappingId id, CancellationToken ct = default)
        => _repository.GetByIdAsync(id, ct);

    public Task<EndpointScopeMapping?> GetByRouteAsync(string httpMethod, string route, CancellationToken ct = default)
        => _repository.GetByRouteAsync(httpMethod, route, ct);

    public Task<List<EndpointScopeMapping>> GetAllAsync(CancellationToken ct = default)
        => _repository.GetAllAsync(ct);

    public async Task<List<EndpointScopeMapping>> GetActiveAsync(CancellationToken ct = default)
    {
        var mappings = await _cache.GetOrCreateAsync(
            CACHE_KEY_ALL_MAPPINGS,
            async entry =>
            {
                entry.SetAbsoluteExpiration(CacheDuration);
                var result = await _repository.GetActiveAsync(ct);
                return result;
            },
            CacheDuration,
            ct);

        return mappings ?? new List<EndpointScopeMapping>();
    }

    public Task<EndpointScopeMapping> InsertAsync(EndpointScopeMapping mapping, CancellationToken ct = default)
    {
        // Invalidate cache on insert
        _cache.Remove(CACHE_KEY_ALL_MAPPINGS);
        return _repository.InsertAsync(mapping, ct);
    }

    public Task UpdateAsync(EndpointScopeMapping mapping, CancellationToken ct = default)
    {
        // Invalidate cache on update
        _cache.Remove(CACHE_KEY_ALL_MAPPINGS);
        return _repository.UpdateAsync(mapping, ct);
    }

    public Task DeleteAsync(EndpointScopeMapping mapping, CancellationToken ct = default)
    {
        // Invalidate cache on delete
        _cache.Remove(CACHE_KEY_ALL_MAPPINGS);
        return _repository.DeleteAsync(mapping, ct);
    }
}

