namespace PropertyService.Domain.Services;

/// <summary>
/// Service interface for retrieving user information from AuthService.
/// </summary>
public interface IUserInfoService
{
    /// <summary>
    /// Gets user information by user IDs.
    /// </summary>
    Task<IEnumerable<UserInfo>> GetUsersByIdsAsync(IEnumerable<int> userIds, CancellationToken ct = default);

    /// <summary>
    /// Gets user information by user ID.
    /// </summary>
    Task<UserInfo?> GetUserByIdAsync(int userId, CancellationToken ct = default);

    /// <summary>
    /// Gets agents for a configuration with website visibility filters.
    /// </summary>
    Task<IEnumerable<AgentInfo>> GetAgentsByConfigurationIdAsync(
        int configurationId,
        bool? orderByTitle = null,
        bool? orderAZRetail = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets agents for child site with optional filters.
    /// </summary>
    Task<AgentsByChildSiteResult> GetAgentsByChildSiteAsync(
        int configurationId,
        int? userTypeId = null,
        int? limit = null,
        bool? rikiSuperAdmin = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets an agent by username.
    /// </summary>
    Task<AgentInfo?> GetAgentByUsernameAsync(string username, CancellationToken ct = default);

    /// <summary>
    /// Gets multiple agents by their user IDs.
    /// </summary>
    Task<IEnumerable<AgentInfo>> GetAgentsByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Gets admin user IDs for a configuration.
    /// </summary>
    Task<IEnumerable<int>> GetAdminUserIdsAsync(int configurationId, CancellationToken ct = default);

    /// <summary>
    /// Gets IDs of users recently modified according to AuthService change tracking.
    /// </summary>
    Task<IEnumerable<int>> GetRecentlyModifiedUserIdsAsync(int sinceMinutes = 5, CancellationToken ct = default);
}

/// <summary>
/// Basic user information.
/// </summary>
public class UserInfo
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}".Trim();
}

/// <summary>
/// Agent information returned from AuthService.
/// Corresponds to AgentDto in AuthService.Application.Models.
/// </summary>
public class AgentInfo
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Title { get; set; }
    public string? ProfileImage { get; set; }
    public string? Username { get; set; }
    public string? Bio { get; set; }
    public string? LinkedIn { get; set; }
    public int? UserTypeId { get; set; }
    public int? Status { get; set; }
    public int? ConfigurationId { get; set; }
    public bool? IsSuperAuthorizedAccount { get; set; }
    public bool? IsWebsiteVisibility { get; set; }
    public int? DisplayOrder { get; set; }

    // Address details
    public string? Street { get; set; }
    public string? Suite { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public string? WorkPhone { get; set; }
    public string? MobilePhone { get; set; }
}

/// <summary>
/// Result for child site agent queries.
/// </summary>
public class AgentsByChildSiteResult
{
    public IEnumerable<AgentInfo> Agents { get; set; } = Enumerable.Empty<AgentInfo>();
    public AgentInfo? SuperAdmin { get; set; }
}
