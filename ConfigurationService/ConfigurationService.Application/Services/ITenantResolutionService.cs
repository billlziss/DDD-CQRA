using ConfigurationService.Application.Models;
using ConfigurationService.Domain.ValueObjects;

namespace ConfigurationService.Application.Services;

/// <summary>
/// Service interface for tenant/configuration resolution.
/// Provides methods to resolve tenant context from activation key and site URL.
/// </summary>
public interface ITenantResolutionService
{
    /// <summary>
    /// Resolves a tenant configuration using activation key and site URL.
    /// This is the primary method for child site tenant resolution.
    /// </summary>
    Task<ConfigurationInfo?> ResolveByActivationKeyAndSiteUrlAsync(string activationKey, string siteUrl, CancellationToken ct = default);

    /// <summary>
    /// Resolves a tenant configuration using only the activation key.
    /// </summary>
    Task<ConfigurationInfo?> ResolveByActivationKeyAsync(string activationKey, CancellationToken ct = default);

    /// <summary>
    /// Resolves a tenant configuration by its ID.
    /// </summary>
    Task<ConfigurationInfo?> ResolveByIdAsync(ConfigurationId configurationId, CancellationToken ct = default);

    /// <summary>
    /// Resolves a tenant configuration by its ID (as integer).
    /// </summary>
    Task<ConfigurationInfo?> ResolveByIdAsync(int configurationId, CancellationToken ct = default);

    /// <summary>
    /// Validates that a configuration is active and can be used.
    /// </summary>
    Task<bool> ValidateConfigurationAsync(int configurationId, CancellationToken ct = default);

    /// <summary>
    /// Validates activation key and site URL credentials.
    /// </summary>
    Task<bool> ValidateCredentialsAsync(string activationKey, string siteUrl, CancellationToken ct = default);
}
