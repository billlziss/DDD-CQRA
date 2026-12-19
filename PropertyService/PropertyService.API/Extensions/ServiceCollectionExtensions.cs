using PropertyService.Application.Commands.Property;
using PropertyService.Infrastructure.Context;
using PropertyService.Infrastructure.Extensions;
using Datum.Shared.Api;
using Datum.Shared.Api.Authentication;
using Datum.Shared.Api.Configuration;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Behaviors;
using Datum.Shared.Domain;
using Datum.Shared.Infrastructure;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace PropertyService.API.Extensions;

/// <summary>
/// Extension methods for configuring PropertyService API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all PropertyService API layer services.
    /// </summary>
    public static IServiceCollection AddPropertyApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddPropertyServiceDbContext(configuration);
        services.AddPropertyRepositories();
        services.AddPropertyApplicationServices(configuration);
        services.AddAzureSearchIndexService();

        // Domain event dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Authentication and Authorization
        services.AddDatumAuthentication(configuration);
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        // Application services
        services.AddMediatRWithValidation();
        services.AddHttpContextAccessor();

        // API infrastructure
        services.AddTransient<Datum.Shared.Api.Health.AuthServiceHealthCheck>();
        services.AddHealthChecks()
            .AddDbContextCheck<PropertyServiceDbContext>("database")
            .AddCheck<Datum.Shared.Api.Health.AuthServiceHealthCheck>(
                "authservice-dependency",
                failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded,
                tags: new[] { "dependencies" });
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        services.AddPropertySwagger();
        services.AddPropertyCors(configuration);

        return services;
    }

    /// <summary>
    /// Adds MediatR and FluentValidation services.
    /// </summary>
    public static IServiceCollection AddMediatRWithValidation(this IServiceCollection services)
    {
        // Register FluentValidation validators from Application assembly
        services.AddValidatorsFromAssemblyContaining<AddFavoriteCommand>();

        // Register MediatR for CQRS pattern (includes both Property and Agent queries)
        // Both handlers are in the same Application assembly
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(AddFavoriteCommandHandler).Assembly);
        });

        // Register shared MediatR pipeline behaviors (validation and logging)
        services.AddSharedBehaviors();

        return services;
    }

    /// <summary>
    /// Adds Swagger/OpenAPI documentation with JWT Bearer security.
    /// </summary>
    public static IServiceCollection AddPropertySwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum Property Service API",
                Version = "v1",
                Description = "Property and Agent management service for Datum APIs"
            });

            // Resolve conflicting actions (same method/path combination)
            // Prefers the first action when conflicts occur
            options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    /// <summary>
    /// Adds CORS policy for Datum APIs.
    /// </summary>
    public static IServiceCollection AddPropertyCors(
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
}

