using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for PropertyAgent entities.
/// </summary>
public class PropertyAgentRepository : IPropertyAgentRepository
{
    private readonly PropertyServiceDbContext _context;

    public PropertyAgentRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PropertyAgent>> GetByPropertyIdAsync(PropertyId propertyId, CancellationToken ct = default)
    {
        return await _context.PropertyAgents
            .Where(x => x.PropertyId == propertyId && x.EntityStatusId == 1)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<PropertyAgent>> GetNotificationEnabledAgentsAsync(PropertyId propertyId, CancellationToken ct = default)
    {
        return await _context.PropertyAgents
            .Where(x => x.PropertyId == propertyId
                && x.EntityStatusId == 1
                && x.IsNotificationEnabled)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<int>> GetNotificationEnabledAgentIdsAsync(PropertyId propertyId, CancellationToken ct = default)
    {
        return await _context.PropertyAgents
            .Where(x => x.PropertyId == propertyId
                && x.EntityStatusId == 1
                && x.IsNotificationEnabled)
            .Select(x => x.AgentId)
            .ToListAsync(ct);
    }

    public async Task<PropertyAgent?> GetByIdAsync(PropertyAgentId id, CancellationToken ct = default)
    {
        return await _context.PropertyAgents
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task AddAsync(PropertyAgent agent, CancellationToken ct = default)
    {
        _context.PropertyAgents.Add(agent);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(PropertyAgent agent, CancellationToken ct = default)
    {
        _context.PropertyAgents.Update(agent);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(PropertyAgent agent, CancellationToken ct = default)
    {
        // Soft delete by setting EntityStatusId
        agent.Update(entityStatusId: 3); // Deleted status
        _context.PropertyAgents.Update(agent);
        await _context.SaveChangesAsync(ct);
    }
}
