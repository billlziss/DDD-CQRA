namespace ConfigurationService.Application.Models;

/// <summary>
/// Request model for activating a configuration.
/// </summary>
public class ActivateConfigurationRequest
{
    public string ActivationKey { get; set; } = string.Empty;
    public string? SiteUrl { get; set; }
}
