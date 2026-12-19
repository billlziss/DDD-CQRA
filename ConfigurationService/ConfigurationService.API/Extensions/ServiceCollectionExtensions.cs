using ConfigurationService.Application.Services;
using ConfigurationService.Domain.Interfaces;
using ConfigurationService.Infrastructure.Extensions;
using ConfigurationService.Infrastructure.Repositories;
using Datum.Shared.Api.CorrelationId;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace ConfigurationService.API.Extensions;

/// <summary>
/// Extension methods for configuring ConfigurationService API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers repositories, services, and application services.
    /// </summary>
    public static IServiceCollection AddConfigurationServices(this IServiceCollection services)
    {
        // Repository - Scoped to share DbContext within request
        services.AddScoped<IConfigurationRepository, ConfigurationRepository>();

        // Read service - Transient since it's stateless
        services.AddTransient<ITenantResolutionService, TenantResolutionService>();

        // Write service - Transient since it's stateless
        services.AddTransient<IConfigurationCommandService, ConfigurationCommandService>();

        return services;
    }

    /// <summary>
    /// Adds Swagger/OpenAPI documentation.
    /// </summary>
    public static IServiceCollection AddConfigurationSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum Configuration Service API",
                Version = "v1",
                Description = "Tenant configuration and resolution service for Datum APIs"
            });
        });

        return services;
    }

    /// <summary>
    /// Adds CORS policy for Datum APIs.
    /// </summary>
    public static IServiceCollection AddConfigurationCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowDatumApis", policy =>
            {
                var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
                if (allowedOrigins != null && allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                }
            });
        });

        return services;
    }

    /// <summary>
    /// Adds all ConfigurationService API layer services.
    /// </summary>
    public static IServiceCollection AddConfigurationApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddConfigurationDbContext(configuration);

        // Application services
        services.AddConfigurationServices();

        // API infrastructure
        services.AddHealthChecks()
            .AddDbContextCheck<Infrastructure.Context.ConfigurationDbContext>("database");
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        services.AddConfigurationSwagger();
        services.AddConfigurationCors(configuration);

        return services;
    }
}
