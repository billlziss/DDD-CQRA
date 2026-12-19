using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiKeyService.Infrastructure.Repositories;

public class ScopeActionRepository : IScopeActionRepository
{
    private readonly ApiKeyServiceDbContext _context;

    public ScopeActionRepository(ApiKeyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<ScopeAction?> GetByIdAsync(ScopeActionId id, CancellationToken ct = default)
    {
        return await _context.ScopeActions
            .FirstOrDefaultAsync(x => x.Id.Value == id.Value, ct);
    }

    public async Task<ScopeAction?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var normalizedCode = code.ToLowerInvariant();
        return await _context.ScopeActions
            .FirstOrDefaultAsync(x => x.Code == normalizedCode, ct);
    }

    public async Task<List<ScopeAction>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.ScopeActions
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(ct);
    }

    public async Task<List<ScopeAction>> GetActiveAsync(CancellationToken ct = default)
    {
        return await _context.ScopeActions
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(string code, CancellationToken ct = default)
    {
        var normalizedCode = code.ToLowerInvariant();
        return await _context.ScopeActions
            .AnyAsync(x => x.Code == normalizedCode, ct);
    }

    public Task<ScopeAction> InsertAsync(ScopeAction action, CancellationToken ct = default)
    {
        _context.ScopeActions.Add(action);
        return Task.FromResult(action);
    }

    public Task UpdateAsync(ScopeAction action, CancellationToken ct = default)
    {
        _context.ScopeActions.Update(action);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(ScopeAction action, CancellationToken ct = default)
    {
        _context.ScopeActions.Remove(action);
        return Task.CompletedTask;
    }
}
