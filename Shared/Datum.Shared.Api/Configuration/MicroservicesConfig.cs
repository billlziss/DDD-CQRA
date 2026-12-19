namespace Datum.Shared.Api.Configuration;

/// <summary>
/// Configuration for microservice base URLs.
/// Provides type-safe access to microservice endpoints across the Datum platform.
/// </summary>
public class MicroservicesConfig
{
    /// <summary>
    /// Configuration section name in appsettings.json.
    /// </summary>
    public const string SectionName = "Microservices";

    /// <summary>
    /// AuthService configuration.
    /// </summary>
    public MicroserviceConfig? AuthService { get; set; }

    /// <summary>
    /// ApiKeyService configuration.
    /// </summary>
    public MicroserviceConfig? ApiKeyService { get; set; }

    /// <summary>
    /// CompanyEnrichment service configuration.
    /// </summary>
    public MicroserviceConfig? CompanyEnrichment { get; set; }

    /// <summary>
    /// Gets the base URL for a specific microservice by name.
    /// </summary>
    /// <param name="serviceName">The name of the microservice (case-insensitive).</param>
    /// <returns>The base URL if configured, otherwise null.</returns>
    public string? GetBaseUrl(string serviceName)
    {
        return serviceName.ToLowerInvariant() switch
        {
            "authservice" => AuthService?.BaseUrl,
            "apikeyservice" => ApiKeyService?.BaseUrl,
            "companyenrichment" => CompanyEnrichment?.BaseUrl,
            _ => null
        };
    }
}

/// <summary>
/// Configuration for an individual microservice.
/// </summary>
public class MicroserviceConfig
{
    /// <summary>
    /// Base URL of the microservice (e.g., "https://authservice.example.com").
    /// Should not include trailing slash.
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Optional timeout in seconds for HTTP requests to this microservice.
    /// Defaults to 30 seconds if not specified.
    /// </summary>
    public int? TimeoutSeconds { get; set; }

    /// <summary>
    /// Gets the timeout as a TimeSpan, defaulting to 30 seconds if not configured.
    /// </summary>
    public TimeSpan GetTimeout() => TimeSpan.FromSeconds(TimeoutSeconds ?? 30);
}

