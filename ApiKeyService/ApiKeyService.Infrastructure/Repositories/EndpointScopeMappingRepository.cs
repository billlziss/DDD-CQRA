using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiKeyService.Infrastructure.Repositories;

public class EndpointScopeMappingRepository : IEndpointScopeMappingRepository
{
    private readonly ApiKeyServiceDbContext _context;

    public EndpointScopeMappingRepository(ApiKeyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<EndpointScopeMapping?> GetByIdAsync(EndpointMappingId id, CancellationToken ct = default)
    {
        return await _context.EndpointScopeMappings
            .FirstOrDefaultAsync(x => x.Id.Value == id.Value, ct);
    }

    public async Task<EndpointScopeMapping?> GetByRouteAsync(string httpMethod, string route, CancellationToken ct = default)
    {
        return await _context.EndpointScopeMappings
            .FirstOrDefaultAsync(
                x => x.HttpMethod == httpMethod.ToUpper() && 
                     x.Route == route.ToLower(), 
                ct);
    }

    public async Task<List<EndpointScopeMapping>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.EndpointScopeMappings
            .OrderBy(x => x.HttpMethod)
            .ThenBy(x => x.Route)
            .ToListAsync(ct);
    }

    public async Task<List<EndpointScopeMapping>> GetActiveAsync(CancellationToken ct = default)
    {
        return await _context.EndpointScopeMappings
            .Where(x => x.IsActive)
            .OrderBy(x => x.HttpMethod)
            .ThenBy(x => x.Route)
            .ToListAsync(ct);
    }

    public Task<EndpointScopeMapping> InsertAsync(EndpointScopeMapping mapping, CancellationToken ct = default)
    {
        _context.EndpointScopeMappings.Add(mapping);
        return Task.FromResult(mapping);
    }

    public Task UpdateAsync(EndpointScopeMapping mapping, CancellationToken ct = default)
    {
        _context.EndpointScopeMappings.Update(mapping);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(EndpointScopeMapping mapping, CancellationToken ct = default)
    {
        _context.EndpointScopeMappings.Remove(mapping);
        return Task.CompletedTask;
    }

}

