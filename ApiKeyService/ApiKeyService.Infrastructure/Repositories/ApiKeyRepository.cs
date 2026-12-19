using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiKeyService.Infrastructure.Repositories;

public class ApiKeyRepository : IApiKeyRepository
{
    private readonly ApiKeyServiceDbContext _context;

    public ApiKeyRepository(ApiKeyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<ApiKey?> GetByIdAsync(ApiKeyId id, CancellationToken ct = default)
    {
        // Use property directly - EF Core value converter handles the comparison
        return await _context.ApiKeys
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<ApiKey?> GetByKeyHashAsync(string keyHash, CancellationToken ct = default)
    {
        return await _context.ApiKeys
            .FirstOrDefaultAsync(x => x.KeyHash == keyHash, ct);
    }

    public async Task<List<ApiKey>> GetByUserIdAsync(UserId userId, CancellationToken ct = default)
    {
        // EF Core has issues with value object converters when using EF.Property in queries.
        // Solution: Load all records and filter in memory, or use raw SQL.
        // For this use case (typically not huge datasets), in-memory filtering is acceptable.
        var userIdValue = userId.Value;
        var allApiKeys = await _context.ApiKeys
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);
        
        return allApiKeys
            .Where(x => x.UserId.Value == userIdValue)
            .ToList();
    }

    public Task<ApiKey> InsertAsync(ApiKey apiKey, CancellationToken ct = default)
    {
        _context.ApiKeys.Add(apiKey);
        return Task.FromResult(apiKey);
    }

    public Task UpdateAsync(ApiKey apiKey, CancellationToken ct = default)
    {
        _context.ApiKeys.Update(apiKey);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(ApiKey apiKey, CancellationToken ct = default)
    {
        _context.ApiKeys.Remove(apiKey);
        return Task.CompletedTask;
    }

    public async Task BulkUpdateLastUsedAsync(Dictionary<int, DateTime> updates, CancellationToken ct = default)
    {
        if (!updates.Any())
            return;

        var apiKeyIds = updates.Keys.ToList();
        var apiKeyIdSet = apiKeyIds.ToHashSet();
        
        // EF Core has issues with value object converters when using Contains() in queries.
        // Load all records and filter in memory to avoid query translation issues.
        // For bulk updates, this approach is acceptable since we're processing in batches.
        var allApiKeys = await _context.ApiKeys
            .ToListAsync(ct);

        var apiKeysToUpdate = allApiKeys
            .Where(x => apiKeyIdSet.Contains(x.Id.Value))
            .ToList();

        foreach (var apiKey in apiKeysToUpdate)
        {
            if (updates.TryGetValue(apiKey.Id.Value, out var lastUsed))
            {
                apiKey.UpdateLastUsed(lastUsed);
            }
        }

        await _context.SaveChangesAsync(ct);
    }
}

