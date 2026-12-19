namespace ContentService.Domain.Interfaces;

/// <summary>
/// Simple DTO for configuration data fetched from AuthService.
/// </summary>
public class ConfigurationDto
{
    public int ConfigurationId { get; set; }
    public string? SiteUrl { get; set; }
    public string? SiteName { get; set; }
    public string? FromEmail { get; set; }
    public string? EmailSignature { get; set; }
}

/// <summary>
/// HTTP client interface for fetching configuration data from AuthService.
/// ContentService must not access the Configurations table directly.
/// </summary>
public interface IAuthServiceConfigurationClient
{
    Task<ConfigurationDto?> GetByIdAsync(int configurationId, CancellationToken ct = default);
    Task<ConfigurationDto?> GetBySiteUrlAsync(string siteUrl, CancellationToken ct = default);
}
