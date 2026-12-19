using ContentService.Domain.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace ContentService.Infrastructure.Services;

/// <summary>
/// HTTP client for fetching configuration data from AuthService.
/// Calls AuthService endpoints instead of querying the Configurations table directly.
/// Base address is set by HttpClientFactory registration in ServiceCollectionExtensions.
/// </summary>
public class AuthServiceConfigurationClient : IAuthServiceConfigurationClient
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AuthServiceConfigurationClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ConfigurationDto?> GetByIdAsync(int configurationId, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"api/v1/configuration/{configurationId}", ct);

            if (!response.IsSuccessStatusCode)
                return null;

            var info = await response.Content.ReadFromJsonAsync<ConfigurationInfoResponse>(_jsonOptions, ct);
            if (info == null)
                return null;

            return new ConfigurationDto
            {
                ConfigurationId = info.ConfigurationId,
                SiteUrl = info.SiteUrl,
                SiteName = info.SiteName,
                FromEmail = info.FromEmail,
                EmailSignature = info.EmailSignature
            };
        }
        catch
        {
            return null;
        }
    }

    public async Task<ConfigurationDto?> GetBySiteUrlAsync(string siteUrl, CancellationToken ct = default)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post,
                "api/v1/configuration/resolve");
            request.Content = JsonContent.Create(new { SiteUrl = siteUrl, ActivationKey = string.Empty });

            var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
                return null;

            var tenantResponse = await response.Content.ReadFromJsonAsync<TenantResolutionWrapper>(_jsonOptions, ct);
            if (tenantResponse?.Configuration == null)
                return null;

            return new ConfigurationDto
            {
                ConfigurationId = tenantResponse.Configuration.ConfigurationId,
                SiteUrl = tenantResponse.Configuration.SiteUrl,
                SiteName = tenantResponse.Configuration.SiteName,
                FromEmail = tenantResponse.Configuration.FromEmail,
                EmailSignature = tenantResponse.Configuration.EmailSignature
            };
        }
        catch
        {
            return null;
        }
    }

    // Internal response models matching AuthService JSON structure

    private class ConfigurationInfoResponse
    {
        public int ConfigurationId { get; set; }
        public string? SiteName { get; set; }
        public string? SiteUrl { get; set; }
        public string? FromEmail { get; set; }
        public string? EmailSignature { get; set; }
    }

    private class TenantResolutionWrapper
    {
        public bool IsValid { get; set; }
        public ConfigurationInfoResponse? Configuration { get; set; }
    }
}
