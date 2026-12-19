using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace Datum.Shared.Api.TenantResolution;

/// <summary>
/// Middleware that resolves the tenant ConfigurationId from X-Activation-Key and X-Site-URL request headers
/// by calling AuthService. Stores the resolved ConfigurationId in HttpContext.Items for downstream use.
/// </summary>
public class TenantResolutionMiddleware
{
    /// <summary>
    /// Key used to store the resolved ConfigurationId in HttpContext.Items.
    /// </summary>
    public const string ConfigurationIdKey = "TenantResolution.ConfigurationId";

    /// <summary>
    /// Key set in HttpContext.Items when X-Activation-Key and X-Site-URL headers were present
    /// but failed to resolve to a valid tenant. Used by RequiresTenantAttribute to return 401.
    /// </summary>
    public const string ResolutionFailedKey = "TenantResolution.Failed";

    private const string ActivationKeyHeader = "X-Activation-Key";
    private const string SiteUrlHeader = "X-Site-URL";
    private const string CachePrefix = "TenantResolution:";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly RequestDelegate _next;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<TenantResolutionMiddleware> _logger;
    private readonly TenantResolutionOptions _options;

    public TenantResolutionMiddleware(
        RequestDelegate next,
        IHttpClientFactory httpClientFactory,
        IMemoryCache memoryCache,
        ILogger<TenantResolutionMiddleware> logger,
        IOptions<TenantResolutionOptions> options)
    {
        _next = next;
        _httpClientFactory = httpClientFactory;
        _memoryCache = memoryCache;
        _logger = logger;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var activationKey = context.Request.Headers[ActivationKeyHeader].FirstOrDefault();
        var siteUrl = context.Request.Headers[SiteUrlHeader].FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(activationKey) && !string.IsNullOrWhiteSpace(siteUrl))
        {
            var cacheKey = $"{CachePrefix}{siteUrl}:{activationKey}";
            int? configId = null;

            if (_options.UseCaching)
            {
                if (_memoryCache.TryGetValue(cacheKey, out int cachedId))
                {
                    configId = cachedId;
                    _logger.LogDebug("Tenant resolved from cache: ConfigurationId={ConfigId} for SiteUrl={SiteUrl}", cachedId, siteUrl);
                }
            }

            if (!configId.HasValue)
            {
                configId = await ResolveConfigurationIdAsync(activationKey, siteUrl, context.RequestAborted);

                if (configId.HasValue && configId.Value > 0 && _options.UseCaching)
                {
                    _memoryCache.Set(cacheKey, configId.Value, CacheDuration);
                }
            }

            if (configId.HasValue && configId.Value > 0)
            {
                context.Items[ConfigurationIdKey] = configId.Value;
                _logger.LogDebug("Tenant ConfigurationId={ConfigId} resolved and stored for request", configId.Value);
            }
            else
            {
                // Headers were provided but did not resolve to a valid tenant.
                // Signal this so RequiresTenantAttribute can return 401 instead of silently proceeding.
                context.Items[ResolutionFailedKey] = true;
                _logger.LogWarning("Tenant resolution failed: X-Activation-Key/X-Site-URL headers present but invalid for SiteUrl={SiteUrl}", siteUrl);
            }
        }

        await _next(context);
    }

    private async Task<int?> ResolveConfigurationIdAsync(string activationKey, string siteUrl, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.ConfigurationBaseUrl))
        {
            _logger.LogWarning("TenantResolution: Neither ConfigurationServiceBaseUrl nor AuthServiceBaseUrl is configured; skipping resolution");
            return null;
        }

        try
        {
            var client = _httpClientFactory.CreateClient("TenantResolution");
            var response = await client.PostAsJsonAsync(
                $"{_options.ConfigurationBaseUrl}/api/v1/configuration/resolve",
                new { ActivationKey = activationKey, SiteUrl = siteUrl },
                ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogDebug("Tenant resolution returned {StatusCode} for SiteUrl={SiteUrl}", response.StatusCode, siteUrl);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<TenantResolutionApiResponse>(JsonOptions, ct);

            if (result?.IsValid == true && result.Configuration != null)
            {
                _logger.LogDebug("Tenant resolved via AuthService: ConfigurationId={ConfigId}", result.Configuration.ConfigurationId);
                return result.Configuration.ConfigurationId;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to resolve tenant configuration for SiteUrl={SiteUrl}", siteUrl);
            return null;
        }
    }

    private class TenantResolutionApiResponse
    {
        public bool IsValid { get; set; }
        public TenantConfigurationResponse? Configuration { get; set; }
    }

    private class TenantConfigurationResponse
    {
        public int ConfigurationId { get; set; }
    }
}

/// <summary>
/// Options for TenantResolutionMiddleware.
/// </summary>
public class TenantResolutionOptions
{
    /// <summary>
    /// Base URL of the ConfigurationService (preferred).
    /// If set, this takes precedence over AuthServiceBaseUrl for tenant resolution.
    /// </summary>
    public string ConfigurationServiceBaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Base URL of the AuthService. Used for tenant resolution when ConfigurationServiceBaseUrl is not set.
    /// Kept for backward compatibility during migration to ConfigurationService.
    /// </summary>
    public string AuthServiceBaseUrl { get; set; } = string.Empty;

    public bool UseCaching { get; set; } = true;

    /// <summary>
    /// Returns the effective base URL for tenant resolution.
    /// Prefers ConfigurationServiceBaseUrl if set, otherwise falls back to AuthServiceBaseUrl.
    /// </summary>
    public string ConfigurationBaseUrl =>
        !string.IsNullOrWhiteSpace(ConfigurationServiceBaseUrl)
            ? ConfigurationServiceBaseUrl
            : AuthServiceBaseUrl;
}
