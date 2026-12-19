using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiKeyService.Infrastructure.Repositories;

public class ScopeDefinitionRepository : IScopeDefinitionRepository
{
    private readonly ApiKeyServiceDbContext _context;

    public ScopeDefinitionRepository(ApiKeyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<ScopeDefinition?> GetByIdAsync(ScopeDefinitionId id, CancellationToken ct = default)
    {
        return await _context.ScopeDefinitions
            .FirstOrDefaultAsync(x => x.Id.Value == id.Value, ct);
    }

    public async Task<ScopeDefinition?> GetByScopeStringAsync(string scopeString, CancellationToken ct = default)
    {
        return await _context.ScopeDefinitions
            .FirstOrDefaultAsync(x => x.ScopeString == scopeString, ct);
    }

    public async Task<List<ScopeDefinition>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.ScopeDefinitions
            .OrderBy(x => x.ScopeString)
            .ToListAsync(ct);
    }

    public async Task<List<ScopeDefinition>> GetActiveAsync(CancellationToken ct = default)
    {
        return await _context.ScopeDefinitions
            .Where(x => x.IsActive)
            .OrderBy(x => x.ScopeString)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(string scopeString, CancellationToken ct = default)
    {
        return await _context.ScopeDefinitions
            .AnyAsync(x => x.ScopeString == scopeString, ct);
    }

    public Task<ScopeDefinition> InsertAsync(ScopeDefinition scope, CancellationToken ct = default)
    {
        _context.ScopeDefinitions.Add(scope);
        return Task.FromResult(scope);
    }

    public Task UpdateAsync(ScopeDefinition scope, CancellationToken ct = default)
    {
        _context.ScopeDefinitions.Update(scope);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(ScopeDefinition scope, CancellationToken ct = default)
    {
        _context.ScopeDefinitions.Remove(scope);
        return Task.CompletedTask;
    }

}

