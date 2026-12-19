using AuthService.Application.Models;
using AuthService.Domain.ValueObjects;

namespace AuthService.Application.Services;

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
    /// <param name="activationKey">The activation key from request headers</param>
    /// <param name="siteUrl">The site URL from request headers</param>
    /// <returns>Configuration info if valid, null if not found or inactive</returns>
    Task<ConfigurationInfo?> ResolveByActivationKeyAndSiteUrlAsync(string activationKey, string siteUrl, CancellationToken ct = default);

    /// <summary>
    /// Resolves a tenant configuration using only the activation key.
    /// </summary>
    /// <param name="activationKey">The activation key</param>
    /// <returns>Configuration info if valid, null if not found or inactive</returns>
    Task<ConfigurationInfo?> ResolveByActivationKeyAsync(string activationKey, CancellationToken ct = default);

    /// <summary>
    /// Resolves a tenant configuration by its ID.
    /// </summary>
    /// <param name="configurationId">The configuration ID</param>
    /// <returns>Configuration info if valid, null if not found or inactive</returns>
    Task<ConfigurationInfo?> ResolveByIdAsync(ConfigurationId configurationId, CancellationToken ct = default);

    /// <summary>
    /// Resolves a tenant configuration by its ID (as integer).
    /// </summary>
    /// <param name="configurationId">The configuration ID as integer</param>
    /// <returns>Configuration info if valid, null if not found or inactive</returns>
    Task<ConfigurationInfo?> ResolveByIdAsync(int configurationId, CancellationToken ct = default);

    /// <summary>
    /// Validates that a configuration is active and can be used.
    /// </summary>
    /// <param name="configurationId">The configuration ID to validate</param>
    /// <returns>True if valid and active, false otherwise</returns>
    Task<bool> ValidateConfigurationAsync(int configurationId, CancellationToken ct = default);

    /// <summary>
    /// Validates activation key and site URL credentials.
    /// </summary>
    /// <param name="activationKey">The activation key</param>
    /// <param name="siteUrl">The site URL</param>
    /// <returns>True if valid, false otherwise</returns>
    Task<bool> ValidateCredentialsAsync(string activationKey, string siteUrl, CancellationToken ct = default);
}

