using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Domain.Interfaces;

public interface IScopeDefinitionRepository
{
    Task<ScopeDefinition?> GetByIdAsync(ScopeDefinitionId id, CancellationToken ct = default);
    Task<ScopeDefinition?> GetByScopeStringAsync(string scopeString, CancellationToken ct = default);
    Task<List<ScopeDefinition>> GetAllAsync(CancellationToken ct = default);
    Task<List<ScopeDefinition>> GetActiveAsync(CancellationToken ct = default);
    Task<bool> ExistsAsync(string scopeString, CancellationToken ct = default);
    Task<ScopeDefinition> InsertAsync(ScopeDefinition scope, CancellationToken ct = default);
    Task UpdateAsync(ScopeDefinition scope, CancellationToken ct = default);
    Task DeleteAsync(ScopeDefinition scope, CancellationToken ct = default);
}
