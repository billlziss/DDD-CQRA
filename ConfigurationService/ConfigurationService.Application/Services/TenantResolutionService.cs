using ConfigurationService.Application.Caching;
using ConfigurationService.Application.Models;
using ConfigurationService.Domain.Entities;
using ConfigurationService.Domain.Interfaces;
using ConfigurationService.Domain.ValueObjects;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ConfigurationService.Application.Services;

/// <summary>
/// Service implementation for tenant/configuration resolution.
/// Handles tenant resolution from activation key and site URL.
/// </summary>
public class TenantResolutionService : ITenantResolutionService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    // Short TTL for negative results: prevents repeated DB hits for invalid/inactive keys
    // while still reflecting deactivation within half a minute.
    private static readonly TimeSpan NegativeCacheDuration = TimeSpan.FromSeconds(30);

    private readonly IConfigurationRepository _configurationRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<TenantResolutionService> _logger;

    public TenantResolutionService(
        IConfigurationRepository configurationRepository,
        IMemoryCache cache,
        ILogger<TenantResolutionService> logger)
    {
        _configurationRepository = configurationRepository;
        _cache = cache;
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

        var normalizedKey = Configuration.NormalizeActivationKey(activationKey);
        var normalizedUrl = Configuration.NormalizeSiteUrl(siteUrl);
        var cacheKey = ConfigurationCacheKeys.ByCombo(normalizedKey, normalizedUrl);

        if (_cache.TryGetValue(cacheKey, out ConfigurationInfo? cached))
        {
            if (cached != null)
                _logger.LogDebug("Tenant resolved from cache: ConfigurationId={ConfigurationId}", cached.ConfigurationId);
            return cached; // null = negative cache hit
        }

        var configuration = await _configurationRepository.GetByActivationKeyAndSiteUrlAsync(activationKey, siteUrl, ct);

        if (configuration == null)
        {
            _logger.LogDebug("Tenant resolution failed: no configuration found for activation key and site URL");
            _cache.Set(cacheKey, (ConfigurationInfo?)null, NegativeCacheDuration);
            return null;
        }

        if (!configuration.CanBeUsed)
        {
            _logger.LogWarning("Tenant resolution failed: configuration {ConfigurationId} is inactive or expired",
                configuration.Id.Value);
            _cache.Set(cacheKey, (ConfigurationInfo?)null, NegativeCacheDuration);
            return null;
        }

        _logger.LogDebug("Tenant resolved successfully: ConfigurationId={ConfigurationId}, SiteName={SiteName}",
            configuration.Id.Value, configuration.SiteName);

        var result = MapToConfigurationInfo(configuration);
        _cache.Set(cacheKey, result, CacheDuration);
        _cache.Set(ConfigurationCacheKeys.ById(result.ConfigurationId), result, CacheDuration);
        return result;
    }

    public async Task<ConfigurationInfo?> ResolveByActivationKeyAsync(string activationKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey))
        {
            _logger.LogDebug("Tenant resolution failed: empty activation key");
            return null;
        }

        var normalizedKey = Configuration.NormalizeActivationKey(activationKey);
        var cacheKey = ConfigurationCacheKeys.ByActivationKey(normalizedKey);

        if (_cache.TryGetValue(cacheKey, out ConfigurationInfo? cached))
        {
            if (cached != null)
                _logger.LogDebug("Tenant resolved from cache: ConfigurationId={ConfigurationId}", cached.ConfigurationId);
            return cached; // null = negative cache hit
        }

        var configuration = await _configurationRepository.GetByActivationKeyAsync(activationKey, ct);

        if (configuration == null)
        {
            _logger.LogDebug("Tenant resolution failed: no configuration found for activation key");
            _cache.Set(cacheKey, (ConfigurationInfo?)null, NegativeCacheDuration);
            return null;
        }

        if (!configuration.CanBeUsed)
        {
            _logger.LogWarning("Tenant resolution failed: configuration {ConfigurationId} is inactive or expired",
                configuration.Id.Value);
            _cache.Set(cacheKey, (ConfigurationInfo?)null, NegativeCacheDuration);
            return null;
        }

        var result = MapToConfigurationInfo(configuration);
        _cache.Set(cacheKey, result, CacheDuration);
        _cache.Set(ConfigurationCacheKeys.ById(result.ConfigurationId), result, CacheDuration);
        return result;
    }

    public async Task<ConfigurationInfo?> ResolveByIdAsync(ConfigurationId configurationId, CancellationToken ct = default)
    {
        var cacheKey = ConfigurationCacheKeys.ById(configurationId.Value);

        if (_cache.TryGetValue(cacheKey, out ConfigurationInfo? cached))
        {
            if (cached != null)
                _logger.LogDebug("Tenant resolved from cache: ConfigurationId={ConfigurationId}", cached.ConfigurationId);
            return cached; // null = negative cache hit
        }

        var configuration = await _configurationRepository.GetByIdAsync(configurationId, ct);

        if (configuration == null)
        {
            _logger.LogDebug("Tenant resolution failed: no configuration found for ID {ConfigurationId}",
                configurationId.Value);
            _cache.Set(cacheKey, (ConfigurationInfo?)null, NegativeCacheDuration);
            return null;
        }

        if (!configuration.CanBeUsed)
        {
            _logger.LogWarning("Tenant resolution failed: configuration {ConfigurationId} is inactive or expired",
                configuration.Id.Value);
            _cache.Set(cacheKey, (ConfigurationInfo?)null, NegativeCacheDuration);
            return null;
        }

        var result = MapToConfigurationInfo(configuration);
        _cache.Set(cacheKey, result, CacheDuration);
        return result;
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

        return await _configurationRepository.IsUsableAsync(ConfigurationId.From(configurationId), ct);
    }

    public async Task<bool> ValidateCredentialsAsync(string activationKey, string siteUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return false;

        return await _configurationRepository.IsUsableAsync(activationKey, siteUrl, ct);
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
