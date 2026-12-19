using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Domain.Interfaces;

public interface IEndpointScopeMappingRepository
{
    Task<EndpointScopeMapping?> GetByIdAsync(EndpointMappingId id, CancellationToken ct = default);
    Task<EndpointScopeMapping?> GetByRouteAsync(string httpMethod, string route, CancellationToken ct = default);
    Task<List<EndpointScopeMapping>> GetAllAsync(CancellationToken ct = default);
    Task<List<EndpointScopeMapping>> GetActiveAsync(CancellationToken ct = default);
    Task<EndpointScopeMapping> InsertAsync(EndpointScopeMapping mapping, CancellationToken ct = default);
    Task UpdateAsync(EndpointScopeMapping mapping, CancellationToken ct = default);
    Task DeleteAsync(EndpointScopeMapping mapping, CancellationToken ct = default);
}
