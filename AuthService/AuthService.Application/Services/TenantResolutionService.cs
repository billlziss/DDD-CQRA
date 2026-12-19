using AuthService.Application.Models;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Services;

/// <summary>
/// Service implementation for tenant/configuration resolution.
/// Handles tenant resolution from activation key and site URL,
/// similar to the child site's APIToken middleware functionality.
/// </summary>
public class TenantResolutionService : ITenantResolutionService
{
    private readonly IConfigurationRepository _configurationRepository;
    private readonly ILogger<TenantResolutionService> _logger;

    public TenantResolutionService(
        IConfigurationRepository configurationRepository,
        ILogger<TenantResolutionService> logger)
    {
        _configurationRepository = configurationRepository;
        _logger = logger;
    }

    public async Task<ConfigurationInfo?> ResolveByActivationKeyAndSiteUrlAsync(
        string activationKey,
        string siteUrl,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
        {
            _logger.LogDebug("Tenant resolution failed: empty activation key or site URL");
            return null;
        }

        var configuration = await _configurationRepository.GetByActivationKeyAndSiteUrlAsync(activationKey, siteUrl, ct);

        if (configuration == null)
        {
            _logger.LogDebug("Tenant resolution failed: no configuration found for activation key and site URL");
            return null;
        }

        if (!configuration.CanBeUsed)
        {
            _logger.LogWarning("Tenant resolution failed: configuration {ConfigurationId} is inactive or expired",
                configuration.Id.Value);
            return null;
        }

        _logger.LogDebug("Tenant resolved successfully: ConfigurationId={ConfigurationId}, SiteName={SiteName}",
            configuration.Id.Value, configuration.SiteName);

        return MapToConfigurationInfo(configuration);
    }

    public async Task<ConfigurationInfo?> ResolveByActivationKeyAsync(string activationKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey))
        {
            _logger.LogDebug("Tenant resolution failed: empty activation key");
            return null;
        }

        var configuration = await _configurationRepository.GetByActivationKeyAsync(activationKey, ct);

        if (configuration == null)
        {
            _logger.LogDebug("Tenant resolution failed: no configuration found for activation key");
            return null;
        }

        if (!configuration.CanBeUsed)
        {
            _logger.LogWarning("Tenant resolution failed: configuration {ConfigurationId} is inactive or expired",
                configuration.Id.Value);
            return null;
        }

        return MapToConfigurationInfo(configuration);
    }

    public async Task<ConfigurationInfo?> ResolveByIdAsync(ConfigurationId configurationId, CancellationToken ct = default)
    {
        var configuration = await _configurationRepository.GetByIdAsync(configurationId, ct);

        if (configuration == null)
        {
            _logger.LogDebug("Tenant resolution failed: no configuration found for ID {ConfigurationId}",
                configurationId.Value);
            return null;
        }

        if (!configuration.CanBeUsed)
        {
            _logger.LogWarning("Tenant resolution failed: configuration {ConfigurationId} is inactive or expired",
                configuration.Id.Value);
            return null;
        }

        return MapToConfigurationInfo(configuration);
    }

    public async Task<ConfigurationInfo?> ResolveByIdAsync(int configurationId, CancellationToken ct = default)
    {
        if (configurationId <= 0)
        {
            _logger.LogDebug("Tenant resolution failed: invalid configuration ID {ConfigurationId}", configurationId);
            return null;
        }

        return await ResolveByIdAsync(ConfigurationId.From(configurationId), ct);
    }

    public async Task<bool> ValidateConfigurationAsync(int configurationId, CancellationToken ct = default)
    {
        if (configurationId <= 0)
            return false;

        var configuration = await _configurationRepository.GetByIdAsync(ConfigurationId.From(configurationId), ct);
        return configuration?.CanBeUsed ?? false;
    }

    public async Task<bool> ValidateCredentialsAsync(string activationKey, string siteUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return false;

        var configuration = await _configurationRepository.GetByActivationKeyAndSiteUrlAsync(activationKey, siteUrl, ct);
        return configuration?.CanBeUsed ?? false;
    }

    private static ConfigurationInfo MapToConfigurationInfo(Domain.Entities.Configuration configuration)
    {
        return new ConfigurationInfo
        {
            ConfigurationId = configuration.Id.Value,
            SiteName = configuration.SiteName,
            SiteUrl = configuration.SiteUrl,
            IsActive = configuration.IsActive,
            IsExpired = configuration.IsExpired,
            CanBeUsed = configuration.CanBeUsed,
            IsParentSite = configuration.IsParentSite,
            IsParentSiteSubscription = configuration.IsParentSiteSubscription,
            IsActiveChildPlugin = configuration.IsActiveChildPlugin,
            AssociatedUserId = configuration.AssociatedUserId,
            ActiveDate = configuration.ActiveDate,
            ExpiredDate = configuration.ExpiredDate,
            FromEmail = configuration.FromEmail,
            EmailSignature = configuration.EmailSignature
        };
    }
}

