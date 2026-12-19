using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Datum.Shared.Api.TenantResolution;

/// <summary>
/// Extension methods for registering and using TenantResolutionMiddleware.
/// </summary>
public static class TenantResolutionServiceExtensions
{
    /// <summary>
    /// Registers the TenantResolutionMiddleware and its dependencies.
    /// Reads AuthService base URL from "Microservices:AuthService:BaseUrl" configuration key.
    /// </summary>
    public static IServiceCollection AddTenantResolution(
        this IServiceCollection services,
        IConfiguration configuration,
        bool useCaching = true)
    {
        services.Configure<TenantResolutionOptions>(options =>
        {
            // Prefer ConfigurationService; fall back to AuthService for backward compatibility
            options.ConfigurationServiceBaseUrl = configuration["Microservices:ConfigurationService:BaseUrl"] ?? string.Empty;
            options.AuthServiceBaseUrl = configuration["Microservices:AuthService:BaseUrl"] ?? string.Empty;
            options.UseCaching = useCaching;
        });

        // Ensure memory cache is registered (idempotent)
        services.AddMemoryCache();

        // Register named HttpClient with proper base address and short timeout.
        // No resilience handler: retries would add latency to every incoming request;
        // failure is handled gracefully (null configId means resolution is skipped).
        services.AddTransient<Datum.Shared.Api.CorrelationId.CorrelationIdDelegatingHandler>();
        services.AddHttpClient("TenantResolution", client =>
        {
            // Prefer ConfigurationService URL; fall back to AuthService URL
            var baseUrl = configuration["Microservices:ConfigurationService:BaseUrl"]
                       ?? configuration["Microservices:AuthService:BaseUrl"];
            if (!string.IsNullOrWhiteSpace(baseUrl))
                client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(5);
        })
        .AddHttpMessageHandler<Datum.Shared.Api.CorrelationId.CorrelationIdDelegatingHandler>();

        return services;
    }

    /// <summary>
    /// Adds TenantResolutionMiddleware to the ASP.NET Core request pipeline.
    /// Should be placed early in the pipeline — after CorrelationId but before Authentication.
    /// </summary>
    public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TenantResolutionMiddleware>();
    }
}
