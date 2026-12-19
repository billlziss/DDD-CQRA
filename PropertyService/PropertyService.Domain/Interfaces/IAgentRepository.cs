using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for Agent entities.
/// </summary>
public interface IAgentRepository
{
    /// <summary>
    /// Gets an agent by ID with related data.
    /// </summary>
    Task<Agent?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Gets multiple agents by their IDs.
    /// </summary>
    Task<IEnumerable<Agent>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Gets an agent by username with related data.
    /// </summary>
    Task<Agent?> GetByUsernameAsync(string username, CancellationToken ct = default);

    /// <summary>
    /// Gets all agents for a configuration with website visibility.
    /// </summary>
    Task<IEnumerable<Agent>> GetAgentsAsync(
        int configurationId,
        bool? orderByTitle = null,
        bool? orderAZRetail = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets agents for child site with pagination support.
    /// </summary>
    Task<(IEnumerable<Agent> Agents, Agent? SuperAdmin)> GetAgentsChildSiteAsync(
        int configurationId,
        int? userTypeId = null,
        int? limit = null,
        bool? rikiSuperAdmin = null,
        CancellationToken ct = default);
}

