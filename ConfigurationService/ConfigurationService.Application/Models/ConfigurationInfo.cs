namespace ConfigurationService.Application.Models;

/// <summary>
/// Represents configuration/tenant information returned from tenant resolution.
/// </summary>
public class ConfigurationInfo
{
    public int ConfigurationId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string SiteUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsExpired { get; set; }
    public bool CanBeUsed { get; set; }
    public bool IsParentSite { get; set; }
    public bool? IsParentSiteSubscription { get; set; }
    public bool? IsActiveChildPlugin { get; set; }
    public int? AssociatedUserId { get; set; }
    public DateTime ActiveDate { get; set; }
    public DateTime? ExpiredDate { get; set; }
    public string? FromEmail { get; set; }
    public string? EmailSignature { get; set; }
}

/// <summary>
/// Request model for tenant resolution by activation key and site URL.
/// </summary>
public class TenantResolutionRequest
{
    public string ActivationKey { get; set; } = string.Empty;
    public string SiteUrl { get; set; } = string.Empty;
}

/// <summary>
/// Response model for tenant resolution.
/// </summary>
public class TenantResolutionResponse
{
    public bool IsValid { get; set; }
    public ConfigurationInfo? Configuration { get; set; }
    public string? ErrorMessage { get; set; }
}
