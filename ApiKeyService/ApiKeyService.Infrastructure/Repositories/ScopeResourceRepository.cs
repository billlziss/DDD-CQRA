using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiKeyService.Infrastructure.Repositories;

public class ScopeResourceRepository : IScopeResourceRepository
{
    private readonly ApiKeyServiceDbContext _context;

    public ScopeResourceRepository(ApiKeyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<ScopeResource?> GetByIdAsync(ScopeResourceId id, CancellationToken ct = default)
    {
        return await _context.ScopeResources
            .FirstOrDefaultAsync(x => x.Id.Value == id.Value, ct);
    }

    public async Task<ScopeResource?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var normalizedCode = code.ToLowerInvariant();
        return await _context.ScopeResources
            .FirstOrDefaultAsync(x => x.Code == normalizedCode, ct);
    }

    public async Task<List<ScopeResource>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.ScopeResources
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(ct);
    }

    public async Task<List<ScopeResource>> GetActiveAsync(CancellationToken ct = default)
    {
        return await _context.ScopeResources
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(string code, CancellationToken ct = default)
    {
        var normalizedCode = code.ToLowerInvariant();
        return await _context.ScopeResources
            .AnyAsync(x => x.Code == normalizedCode, ct);
    }

    public Task<ScopeResource> InsertAsync(ScopeResource resource, CancellationToken ct = default)
    {
        _context.ScopeResources.Add(resource);
        return Task.FromResult(resource);
    }

    public Task UpdateAsync(ScopeResource resource, CancellationToken ct = default)
    {
        _context.ScopeResources.Update(resource);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(ScopeResource resource, CancellationToken ct = default)
    {
        _context.ScopeResources.Remove(resource);
        return Task.CompletedTask;
    }
}
