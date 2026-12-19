using ConfigurationService.Application.Caching;
using ConfigurationService.Application.Models;
using ConfigurationService.Domain.Interfaces;
using Datum.Shared.Api;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ConfigurationEntity = ConfigurationService.Domain.Entities.Configuration;

namespace ConfigurationService.Application.Services;

/// <summary>
/// Handles configuration write operations: activate and add-page.
/// Owns DB writes, cache eviction, and ActiveDate rate-limiting.
/// </summary>
public class ConfigurationCommandService : IConfigurationCommandService
{
    private static readonly TimeSpan ActiveDateUpdateThreshold = TimeSpan.FromMinutes(5);

    private readonly IConfigurationRepository _configurationRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ConfigurationCommandService> _logger;

    public ConfigurationCommandService(
        IConfigurationRepository configurationRepository,
        IMemoryCache cache,
        ILogger<ConfigurationCommandService> logger)
    {
        _configurationRepository = configurationRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<ConfigurationInfo>> ActivateAsync(
        string activationKey,
        string siteUrl,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return Result<ConfigurationInfo>.Failure("Activation key and site URL are required");

        var configuration = await _configurationRepository.GetByActivationKeyAndSiteUrlAsync(activationKey, siteUrl, ct);

        if (configuration == null)
        {
            _logger.LogWarning("Activation failed: configuration not found for activation key and site URL");
            return Result<ConfigurationInfo>.NotFound("Activation key is not registered. Please contact administrator.");
        }

        if (!configuration.CanBeUsed)
        {
            _logger.LogWarning("Activation failed: configuration {ConfigurationId} is inactive or expired", configuration.Id.Value);
            return Result<ConfigurationInfo>.Failure("Configuration is inactive or expired");
        }

        configuration.UpdateActiveDate();
        await _configurationRepository.UpdateAsync(configuration, ct);

        _logger.LogInformation("Configuration activated: ConfigurationId={ConfigurationId}", configuration.Id.Value);

        // Evict stale cache entries — ActivationKey and SiteUrl are stored pre-normalized.
        _cache.Remove(ConfigurationCacheKeys.ByCombo(configuration.ActivationKey, configuration.SiteUrl));
        _cache.Remove(ConfigurationCacheKeys.ByActivationKey(configuration.ActivationKey));
        _cache.Remove(ConfigurationCacheKeys.ById(configuration.Id.Value));

        return Result<ConfigurationInfo>.Success(new ConfigurationInfo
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
        });
    }

    public async Task<Result<bool>> AddPageAsync(
        string activationKey,
        string? siteUrl,
        CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(activationKey))
                return Result<bool>.Success(true);

            var normalizedSiteUrl = string.IsNullOrWhiteSpace(siteUrl)
                ? null
                : ConfigurationEntity.NormalizeSiteUrl(siteUrl);

            ConfigurationEntity? configuration;
            if (!string.IsNullOrWhiteSpace(normalizedSiteUrl))
                configuration = await _configurationRepository.GetByActivationKeyAndSiteUrlAsync(activationKey, normalizedSiteUrl, ct);
            else
                configuration = await _configurationRepository.GetByActivationKeyAsync(activationKey, ct);

            if (configuration != null && configuration.CanBeUsed)
            {
                // Rate-limit: only write if ActiveDate hasn't been updated within the threshold.
                if (configuration.ActiveDate < DateTime.UtcNow.Subtract(ActiveDateUpdateThreshold))
                {
                    configuration.UpdateActiveDate();
                    await _configurationRepository.UpdateAsync(configuration, ct);

                    _cache.Remove(ConfigurationCacheKeys.ByCombo(configuration.ActivationKey, configuration.SiteUrl));
                    _cache.Remove(ConfigurationCacheKeys.ByActivationKey(configuration.ActivationKey));
                    _cache.Remove(ConfigurationCacheKeys.ById(configuration.Id.Value));

                    _logger.LogDebug("ActiveDate updated for ConfigurationId={ConfigurationId}", configuration.Id.Value);
                }
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in AddPage for activation key");
            return Result<bool>.Success(true); // Always succeed (datum_child_api behaviour)
        }
    }
}
