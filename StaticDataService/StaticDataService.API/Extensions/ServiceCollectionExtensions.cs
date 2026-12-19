using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Api.Filters;
using Microsoft.OpenApi.Models;
using StaticDataService.Application.Services;
using StaticDataService.Infrastructure.Context;
using StaticDataService.Infrastructure.Extensions;

namespace StaticDataService.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStaticDataApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddStaticDataDbContext(configuration);
        services.AddStaticDataRepositories();

        services.AddScoped<IStaticDataService, StaticDataApplicationService>();
        services.AddScoped<GlobalExceptionFilter>();

        services.AddHealthChecks()
            .AddDbContextCheck<StaticDataDbContext>("database");

        services.AddControllers(options =>
            {
                options.Filters.Add<GlobalExceptionFilter>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum Static Data Service API",
                Version = "v1",
                Description = "Read-only static/lookup data service for Datum APIs"
            });
        });

        services.AddCors(options =>
        {
            options.AddPolicy("AllowDatumApis", policy =>
            {
                var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
                if (allowedOrigins is { Length: > 0 })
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
}
