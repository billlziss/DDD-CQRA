using Datum.Shared.Api.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Datum.Shared.Api.Authentication;

/// <summary>
/// Extension methods for configuring shared authentication services.
/// Provides easy setup for API Key and JWT Bearer authentication via AuthService and ApiKeyService.
/// </summary>
public static class AuthenticationServiceCollectionExtensions
{
    /// <summary>
    /// Adds Datum shared authentication with both API Key and JWT Bearer support.
    /// API keys are validated via ApiKeyService, JWT tokens via AuthService.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Configuration containing Microservices:AuthService:BaseUrl and Microservices:ApiKeyService:BaseUrl.</param>
    /// <param name="defaultScheme">Default authentication scheme. Defaults to JWT Bearer.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddDatumAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        string defaultScheme = JwtBearerAuthenticationOptions.DefaultScheme)
    {
        // Register MicroservicesConfig for type-safe access
        services.Configure<MicroservicesConfig>(configuration.GetSection(MicroservicesConfig.SectionName));

        // Get microservices configuration (with fallback to legacy format for backward compatibility)
        var microservicesConfig = configuration.GetSection(MicroservicesConfig.SectionName).Get<MicroservicesConfig>();

        var authServiceBaseUrl = microservicesConfig?.AuthService?.BaseUrl
            ?? configuration["Microservices:AuthService:BaseUrl"]
            ?? configuration["AuthService:BaseUrl"];
        var apiKeyServiceBaseUrl = microservicesConfig?.ApiKeyService?.BaseUrl
            ?? configuration["Microservices:ApiKeyService:BaseUrl"]
            ?? configuration["ApiKeyService:BaseUrl"];

        var authServiceTimeout = microservicesConfig?.AuthService?.GetTimeout() ?? TimeSpan.FromSeconds(30);
        var apiKeyServiceTimeout = microservicesConfig?.ApiKeyService?.GetTimeout() ?? TimeSpan.FromSeconds(30);

        // Register HttpClient for API Key validation (calls ApiKeyService)
        if (!string.IsNullOrEmpty(apiKeyServiceBaseUrl))
        {
            services.AddHttpClient<IApiKeyValidator, HttpApiKeyValidator>(client =>
            {
                client.BaseAddress = new Uri(apiKeyServiceBaseUrl.TrimEnd('/'));
                client.Timeout = apiKeyServiceTimeout;
            });
        }

        // Register HttpClient for JWT Bearer validation (calls AuthService)
        if (!string.IsNullOrEmpty(authServiceBaseUrl))
        {
            services.AddHttpClient(nameof(JwtBearerAuthenticationHandler), client =>
            {
                client.BaseAddress = new Uri(authServiceBaseUrl.TrimEnd('/'));
                client.Timeout = authServiceTimeout;
            });
        }

        // Configure authentication
        var authBuilder = services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = defaultScheme;
            options.DefaultChallengeScheme = defaultScheme;
        });

        // Add API Key authentication if ApiKeyService is configured
        if (!string.IsNullOrEmpty(apiKeyServiceBaseUrl))
        {
            authBuilder.AddApiKey();
        }

        // Add JWT Bearer authentication if AuthService is configured
        if (!string.IsNullOrEmpty(authServiceBaseUrl))
        {
            authBuilder.AddJwtBearerViaAuthService(options =>
            {
                options.AuthServiceBaseUrl = authServiceBaseUrl;
            });
        }

        return services;
    }

    /// <summary>
    /// Adds Datum shared authorization with support for multiple authentication schemes.
    /// Configures default policy to accept both API Key and JWT Bearer authentication.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Configuration containing Microservices:AuthService:BaseUrl and Microservices:ApiKeyService:BaseUrl.</param>
    /// <param name="configurePolicy">Optional action to further configure the default policy builder.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddDatumAuthorization(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<AuthorizationPolicyBuilder>? configurePolicy = null)
    {
        // Get microservices configuration (with fallback to legacy format for backward compatibility)
        var microservicesConfig = configuration.GetSection(MicroservicesConfig.SectionName).Get<MicroservicesConfig>();

        var authServiceBaseUrl = microservicesConfig?.AuthService?.BaseUrl
            ?? configuration["Microservices:AuthService:BaseUrl"]
            ?? configuration["AuthService:BaseUrl"];
        var apiKeyServiceBaseUrl = microservicesConfig?.ApiKeyService?.BaseUrl
            ?? configuration["Microservices:ApiKeyService:BaseUrl"]
            ?? configuration["ApiKeyService:BaseUrl"];

        services.AddAuthorization(options =>
        {
            var policyBuilder = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser();

            // Add configured authentication schemes
            if (!string.IsNullOrEmpty(apiKeyServiceBaseUrl))
            {
                policyBuilder.AddAuthenticationSchemes(ApiKeyAuthenticationOptions.DefaultScheme);
            }

            if (!string.IsNullOrEmpty(authServiceBaseUrl))
            {
                policyBuilder.AddAuthenticationSchemes(JwtBearerAuthenticationOptions.DefaultScheme);
            }

            // Allow additional policy configuration
            configurePolicy?.Invoke(policyBuilder);

            options.DefaultPolicy = policyBuilder.Build();

            // Common policies
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        return services;
    }

    /// <summary>
    /// Adds both Datum authentication and authorization in one call.
    /// This is the recommended method for most microservices.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Configuration containing Microservices section with AuthService and ApiKeyService BaseUrl.</param>
    /// <param name="defaultScheme">Default authentication scheme. Defaults to JWT Bearer.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddDatumAuthenticationAndAuthorization(
        this IServiceCollection services,
        IConfiguration configuration,
        string defaultScheme = JwtBearerAuthenticationOptions.DefaultScheme)
    {
        services.AddDatumAuthentication(configuration, defaultScheme);
        services.AddDatumAuthorization(configuration);
        return services;
    }
}
