using UserDirectoryService.Application.Models;

namespace UserDirectoryService.Application.Interfaces;

/// <summary>
/// Repository interface for querying agent data (Users JOIN UserContactMapping JOIN UserAddressDetails).
/// UserDirectoryService owns the read path for these tables.
/// </summary>
public interface IAgentQueryRepository
{
    /// <summary>
    /// Gets agents for a configuration with website visibility filters.
    /// </summary>
    Task<IEnumerable<AgentDto>> GetByConfigurationIdAsync(
        int configurationId,
        bool? orderByTitle = null,
        bool? orderAZRetail = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets agents for child site with optional user type filter and limit.
    /// Returns agents and optionally a super admin.
    /// </summary>
    Task<(IEnumerable<AgentDto> Agents, AgentDto? SuperAdmin)> GetByChildSiteAsync(
        int configurationId,
        int? userTypeId = null,
        int? limit = null,
        bool? rikiSuperAdmin = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets an agent by username.
    /// </summary>
    Task<AgentDto?> GetByUsernameAsync(string username, CancellationToken ct = default);

    /// <summary>
    /// Gets multiple agents by their user IDs.
    /// </summary>
    Task<IEnumerable<AgentDto>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Gets admin user IDs for a configuration.
    /// </summary>
    Task<IEnumerable<int>> GetAdminUserIdsAsync(int configurationId, CancellationToken ct = default);

    /// <summary>
    /// Gets IDs of users modified within the last N minutes (via UserWatermark change-tracking table).
    /// </summary>
    Task<IEnumerable<int>> GetRecentlyModifiedUserIdsAsync(int sinceMinutes, CancellationToken ct = default);
}
