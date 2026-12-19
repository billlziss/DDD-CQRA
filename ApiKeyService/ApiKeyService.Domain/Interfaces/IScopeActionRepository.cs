using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Domain.Interfaces;

public interface IScopeActionRepository
{
    Task<ScopeAction?> GetByIdAsync(ScopeActionId id, CancellationToken ct = default);
    Task<ScopeAction?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<List<ScopeAction>> GetAllAsync(CancellationToken ct = default);
    Task<List<ScopeAction>> GetActiveAsync(CancellationToken ct = default);
    Task<bool> ExistsAsync(string code, CancellationToken ct = default);
    Task<ScopeAction> InsertAsync(ScopeAction action, CancellationToken ct = default);
    Task UpdateAsync(ScopeAction action, CancellationToken ct = default);
    Task DeleteAsync(ScopeAction action, CancellationToken ct = default);
}
