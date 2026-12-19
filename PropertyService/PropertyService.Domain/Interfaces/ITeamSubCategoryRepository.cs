using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for TeamSubCategory entities.
/// </summary>
public interface ITeamSubCategoryRepository
{
    /// <summary>
    /// Gets all team sub categories for a configuration.
    /// </summary>
    Task<IEnumerable<TeamSubCategory>> GetByConfigurationIdAsync(
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets agent count for a specific team sub category.
    /// agentIds must be pre-fetched from AuthService for the relevant configuration.
    /// </summary>
    Task<int> GetAgentCountAsync(
        int teamSubCategoryId,
        IEnumerable<int> agentIds,
        CancellationToken ct = default);

    /// <summary>
    /// Gets agent counts for multiple team sub categories in a single query (prevents N+1).
    /// agentIds must be pre-fetched from AuthService for the relevant configuration.
    /// Returns a dictionary mapping teamSubCategoryId to agent count.
    /// </summary>
    Task<Dictionary<int, int>> GetAgentCountsBatchAsync(
        IEnumerable<int> teamSubCategoryIds,
        IEnumerable<int> agentIds,
        CancellationToken ct = default);
}
