using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Domain.Interfaces;

public interface IScopeResourceRepository
{
    Task<ScopeResource?> GetByIdAsync(ScopeResourceId id, CancellationToken ct = default);
    Task<ScopeResource?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<List<ScopeResource>> GetAllAsync(CancellationToken ct = default);
    Task<List<ScopeResource>> GetActiveAsync(CancellationToken ct = default);
    Task<bool> ExistsAsync(string code, CancellationToken ct = default);
    Task<ScopeResource> InsertAsync(ScopeResource resource, CancellationToken ct = default);
    Task UpdateAsync(ScopeResource resource, CancellationToken ct = default);
    Task DeleteAsync(ScopeResource resource, CancellationToken ct = default);
}
