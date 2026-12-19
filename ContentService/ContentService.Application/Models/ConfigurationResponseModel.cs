namespace ContentService.Application.Models;

/// <summary>
/// Response model for site configuration.
/// </summary>
public class ConfigurationResponseModel
{
    public string? SendGridEmail { get; set; }
    public string? SendGridName { get; set; }
    public string? SiteUrl { get; set; }
    public string? SiteName { get; set; }
    public string? EmailSignature { get; set; }
}

/// <summary>
/// Response model for plugin activation with configuration.
/// </summary>
public class PluginActivationResponseModel
{
    public int ConfigurationId { get; set; }
    public string? SiteName { get; set; }
    public string? SiteUrl { get; set; }
    public string? ActivationKey { get; set; }
    public int? Status { get; set; }
}

/// <summary>
/// Response model for insight page access check.
/// </summary>
public class InsightPageAccessResponseModel
{
    public string Type { get; set; } = "Pending";
}

/// <summary>
/// Response model for non-hosted insight redirect.
/// </summary>
public class NonHostedInsightResponseModel
{
    public string? Url { get; set; }
}

/// <summary>
/// Response model for check insight page token.
/// </summary>
public class CheckInsightPageResponseModel
{
    public int? UserId { get; set; }
    public string Type { get; set; } = "same";
    public int? InsightId { get; set; }
    public int? ConfigurationId { get; set; }
    public int? HostedConfigurationId { get; set; }
}
