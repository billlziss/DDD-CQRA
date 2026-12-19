using PropertyService.Domain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace PropertyService.Infrastructure.Services;

/// <summary>
/// AuthService implementation for retrieving user and agent information.
/// Makes HTTP calls to AuthService to get user/agent details.
/// </summary>
public class AuthServiceUserInfoService : IUserInfoService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthServiceUserInfoService> _logger;

    public AuthServiceUserInfoService(
        HttpClient httpClient,
        ILogger<AuthServiceUserInfoService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IEnumerable<UserInfo>> GetUsersByIdsAsync(IEnumerable<int> userIds, CancellationToken ct = default)
    {
        var idList = userIds.ToList();
        if (!idList.Any())
            return Enumerable.Empty<UserInfo>();

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/users/batch", new { UserIds = idList }, ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get users from AuthService: StatusCode={StatusCode}",
                    response.StatusCode);
                return Enumerable.Empty<UserInfo>();
            }

            var result = await response.Content.ReadFromJsonAsync<UsersResponse>(ct);
            return result?.Users ?? Enumerable.Empty<UserInfo>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching users from AuthService: UserIds={UserIds}", string.Join(",", idList));
            return Enumerable.Empty<UserInfo>();
        }
    }

    public async Task<UserInfo?> GetUserByIdAsync(int userId, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/users/{userId}", ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get user from AuthService: UserId={UserId}, StatusCode={StatusCode}",
                    userId,
                    response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<UserInfo>(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user from AuthService: UserId={UserId}", userId);
            return null;
        }
    }

    public async Task<IEnumerable<AgentInfo>> GetAgentsByConfigurationIdAsync(
        int configurationId,
        bool? orderByTitle = null,
        bool? orderAZRetail = null,
        CancellationToken ct = default)
    {
        try
        {
            var url = BuildUrl($"/api/v1/agents",
                ("configurationId", configurationId.ToString()),
                ("orderByTitle", orderByTitle?.ToString().ToLower()),
                ("orderAZRetail", orderAZRetail?.ToString().ToLower()));

            var response = await _httpClient.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get agents from AuthService: ConfigurationId={ConfigurationId}, StatusCode={StatusCode}",
                    configurationId, response.StatusCode);
                return Enumerable.Empty<AgentInfo>();
            }

            var result = await response.Content.ReadFromJsonAsync<IEnumerable<AgentInfo>>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
            return result ?? Enumerable.Empty<AgentInfo>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching agents from AuthService: ConfigurationId={ConfigurationId}", configurationId);
            return Enumerable.Empty<AgentInfo>();
        }
    }

    public async Task<AgentsByChildSiteResult> GetAgentsByChildSiteAsync(
        int configurationId,
        int? userTypeId = null,
        int? limit = null,
        bool? rikiSuperAdmin = null,
        CancellationToken ct = default)
    {
        try
        {
            var url = BuildUrl($"/api/v1/agents/child-site",
                ("configurationId", configurationId.ToString()),
                ("userTypeId", userTypeId?.ToString()),
                ("limit", limit?.ToString()),
                ("rikiSuperAdmin", rikiSuperAdmin?.ToString().ToLower()));

            var response = await _httpClient.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get child site agents from AuthService: ConfigurationId={ConfigurationId}, StatusCode={StatusCode}",
                    configurationId, response.StatusCode);
                return new AgentsByChildSiteResult();
            }

            var result = await response.Content.ReadFromJsonAsync<AgentsByChildSiteResult>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
            return result ?? new AgentsByChildSiteResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching child site agents from AuthService: ConfigurationId={ConfigurationId}", configurationId);
            return new AgentsByChildSiteResult();
        }
    }

    public async Task<AgentInfo?> GetAgentByUsernameAsync(string username, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/v1/agents/by-username/{Uri.EscapeDataString(username)}", ct);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get agent by username from AuthService: Username={Username}, StatusCode={StatusCode}",
                    username, response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AgentInfo>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching agent by username from AuthService: Username={Username}", username);
            return null;
        }
    }

    public async Task<IEnumerable<AgentInfo>> GetAgentsByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        if (!idList.Any())
            return Enumerable.Empty<AgentInfo>();

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/v1/agents/by-ids", new { UserIds = idList }, ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get agents by IDs from AuthService: StatusCode={StatusCode}",
                    response.StatusCode);
                return Enumerable.Empty<AgentInfo>();
            }

            var result = await response.Content.ReadFromJsonAsync<IEnumerable<AgentInfo>>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
            return result ?? Enumerable.Empty<AgentInfo>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching agents by IDs from AuthService: Ids={Ids}", string.Join(",", idList));
            return Enumerable.Empty<AgentInfo>();
        }
    }

    public async Task<IEnumerable<int>> GetAdminUserIdsAsync(int configurationId, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/v1/agents/admin-ids?configurationId={configurationId}", ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get admin user IDs from AuthService: ConfigurationId={ConfigurationId}, StatusCode={StatusCode}",
                    configurationId, response.StatusCode);
                return Enumerable.Empty<int>();
            }

            var result = await response.Content.ReadFromJsonAsync<IEnumerable<int>>(ct);
            return result ?? Enumerable.Empty<int>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching admin user IDs from AuthService: ConfigurationId={ConfigurationId}", configurationId);
            return Enumerable.Empty<int>();
        }
    }

    public async Task<IEnumerable<int>> GetRecentlyModifiedUserIdsAsync(int sinceMinutes = 5, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/v1/agents/recently-modified?sinceMinutes={sinceMinutes}", ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get recently modified user IDs from AuthService: StatusCode={StatusCode}",
                    response.StatusCode);
                return Enumerable.Empty<int>();
            }

            var result = await response.Content.ReadFromJsonAsync<IEnumerable<int>>(ct);
            return result ?? Enumerable.Empty<int>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching recently modified user IDs from AuthService");
            return Enumerable.Empty<int>();
        }
    }

    private static string BuildUrl(string path, params (string Key, string? Value)[] queryParams)
    {
        var queryParts = queryParams
            .Where(p => p.Value != null)
            .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!)}");

        var query = string.Join("&", queryParts);
        return string.IsNullOrEmpty(query) ? path : $"{path}?{query}";
    }

    private class UsersResponse
    {
        public List<UserInfo> Users { get; set; } = new();
    }
}
