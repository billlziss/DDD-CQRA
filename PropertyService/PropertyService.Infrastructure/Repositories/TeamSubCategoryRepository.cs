using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

public class TeamSubCategoryRepository : ITeamSubCategoryRepository
{
    private readonly PropertyServiceDbContext _context;

    public TeamSubCategoryRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TeamSubCategory>> GetByConfigurationIdAsync(
        int configurationId,
        CancellationToken ct = default)
    {
        return await _context.TeamSubCategories
            .Where(t => t.ConfigurationId == configurationId && !t.IsDeleted)
            .ToListAsync(ct);
    }

    public async Task<int> GetAgentCountAsync(
        int teamSubCategoryId,
        IEnumerable<int> agentIds,
        CancellationToken ct = default)
    {
        var agentIdsList = agentIds.ToList();
        if (!agentIdsList.Any())
            return 0;

        return await _context.UserTeamCategories
            .Where(utc => utc.TeamCategoryId == teamSubCategoryId
                && agentIdsList.Contains(utc.UserId))
            .CountAsync(ct);
    }

    /// <summary>
    /// Gets agent counts for multiple team sub categories in a single query (prevents N+1).
    /// agentIds must be pre-fetched from AuthService for the relevant configuration.
    /// </summary>
    public async Task<Dictionary<int, int>> GetAgentCountsBatchAsync(
        IEnumerable<int> teamSubCategoryIds,
        IEnumerable<int> agentIds,
        CancellationToken ct = default)
    {
        var categoryIdsList = teamSubCategoryIds.ToList();
        if (!categoryIdsList.Any())
            return new Dictionary<int, int>();

        var agentIdsList = agentIds.ToList();

        var result = categoryIdsList.ToDictionary(id => id, id => 0);

        if (!agentIdsList.Any())
            return result;

        var counts = await _context.UserTeamCategories
            .Where(utc => categoryIdsList.Contains(utc.TeamCategoryId)
                && agentIdsList.Contains(utc.UserId))
            .GroupBy(utc => utc.TeamCategoryId)
            .Select(g => new { TeamCategoryId = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        foreach (var count in counts)
        {
            result[count.TeamCategoryId] = count.Count;
        }

        return result;
    }
}
