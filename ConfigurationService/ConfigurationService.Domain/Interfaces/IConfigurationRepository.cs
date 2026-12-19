using ConfigurationService.Domain.Entities;
using ConfigurationService.Domain.ValueObjects;

namespace ConfigurationService.Domain.Interfaces;

/// <summary>
/// Repository interface for tenant configuration operations.
/// Provides methods for tenant resolution and configuration management.
/// </summary>
public interface IConfigurationRepository
{
    /// <summary>
    /// Gets a configuration by its ID.
    /// </summary>
    Task<Configuration?> GetByIdAsync(ConfigurationId configurationId, CancellationToken ct = default);

    /// <summary>
    /// Gets a configuration by its activation key.
    /// </summary>
    Task<Configuration?> GetByActivationKeyAsync(string activationKey, CancellationToken ct = default);

    /// <summary>
    /// Gets a configuration by activation key and site URL combination.
    /// This is the primary method for tenant resolution in child site context.
    /// </summary>
    Task<Configuration?> GetByActivationKeyAndSiteUrlAsync(string activationKey, string siteUrl, CancellationToken ct = default);

    /// <summary>
    /// Gets a configuration by site URL.
    /// </summary>
    Task<Configuration?> GetBySiteUrlAsync(string siteUrl, CancellationToken ct = default);

    /// <summary>
    /// Gets the configuration associated with a user.
    /// </summary>
    Task<Configuration?> GetByAssociatedUserIdAsync(int userId, CancellationToken ct = default);

    /// <summary>
    /// Gets all active configurations.
    /// </summary>
    Task<List<Configuration>> GetAllActiveAsync(CancellationToken ct = default);

    /// <summary>
    /// Returns true if a configuration matching the given activation key and site URL exists, is active, and is not expired.
    /// Uses a scalar EXISTS query — does not load the full entity.
    /// </summary>
    Task<bool> IsUsableAsync(string activationKey, string siteUrl, CancellationToken ct = default);

    /// <summary>
    /// Returns true if the configuration with the given ID exists, is active, and is not expired.
    /// Uses a scalar EXISTS query — does not load the full entity.
    /// </summary>
    Task<bool> IsUsableAsync(ConfigurationId configurationId, CancellationToken ct = default);

    /// <summary>
    /// Checks if an activation key exists.
    /// </summary>
    Task<bool> ActivationKeyExistsAsync(string activationKey, CancellationToken ct = default);

    /// <summary>
    /// Checks if a site URL exists.
    /// </summary>
    Task<bool> SiteUrlExistsAsync(string siteUrl, CancellationToken ct = default);

    /// <summary>
    /// Inserts a new configuration.
    /// </summary>
    Task<Configuration> InsertAsync(Configuration configuration, CancellationToken ct = default);

    /// <summary>
    /// Updates an existing configuration and saves changes.
    /// </summary>
    Task UpdateAsync(Configuration configuration, CancellationToken ct = default);

    /// <summary>
    /// Deletes a configuration (soft delete by deactivating).
    /// </summary>
    Task DeactivateAsync(ConfigurationId configurationId, CancellationToken ct = default);
}
