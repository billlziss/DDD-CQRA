using Datum.Shared.Api.CorrelationId;
using Microsoft.OpenApi.Models;
using UserDirectoryService.Infrastructure.Context;
using UserDirectoryService.Infrastructure.Extensions;

namespace UserDirectoryService.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUserDirectoryApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddUserDirectoryDbContext(configuration);

        services.AddHealthChecks()
            .AddDbContextCheck<UserDirectoryDbContext>("database");

        // Controllers
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });

        // Swagger
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum User Directory Service API",
                Version = "v1",
                Description = "Read-only agent directory queries for internal microservice use"
            });
        });

        // CORS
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
}
