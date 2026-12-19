using ContentService.Application.Commands.ContactForm;
using ContentService.Application.Commands.Insights;
using ContentService.Application.Commands.Newsletter;
using ContentService.Application.Queries.Insights;
using ContentService.Infrastructure.Context;
using ContentService.Infrastructure.Extensions;
using Datum.Shared.Api;
using Datum.Shared.Api.TenantResolution;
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
using Microsoft.Extensions.Caching.Memory;
using Microsoft.OpenApi.Models;

namespace ContentService.API.Extensions;

/// <summary>
/// Extension methods for configuring ContentService API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all ContentService API layer services.
    /// </summary>
    public static IServiceCollection AddContentApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddContentServiceDbContext(configuration);
        services.AddContentRepositories();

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

        // Tenant resolution service (calls AuthService to resolve ConfigurationId from headers)
        // Uses shared implementation from Datum.Shared.Api with caching enabled
        services.AddTenantResolution(configuration, useCaching: true);

        // API infrastructure
        services.AddTransient<Datum.Shared.Api.Health.AuthServiceHealthCheck>();
        services.AddHealthChecks()
            .AddDbContextCheck<ContentServiceDbContext>("database")
            .AddCheck<Datum.Shared.Api.Health.AuthServiceHealthCheck>(
                "authservice-dependency",
                failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded,
                tags: new[] { "dependencies" });
        services.AddControllers(options =>
            {
                // Security: Add request size limits to prevent DoS attacks
                options.MaxModelBindingCollectionSize = 1000; // Limit collection size
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        
        // Security: Configure request size limits globally
        services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10 MB
            options.ValueLengthLimit = 2 * 1024 * 1024; // 2 MB per field
            options.ValueCountLimit = 1000; // Max 1000 fields
        });
        services.AddContentSwagger();
        services.AddContentCors(configuration);

        return services;
    }

    /// <summary>
    /// Adds MediatR and FluentValidation services.
    /// </summary>
    public static IServiceCollection AddMediatRWithValidation(this IServiceCollection services)
    {
        // Register FluentValidation validators from Application assembly
        services.AddValidatorsFromAssemblyContaining<GetInsightListingQuery>();

        // Register MediatR for CQRS pattern (includes Newsletter, ContactForm, and Insights commands)
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(GetInsightListingQueryHandler).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(SubscribeNewsletterCommandHandler).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(SubmitContactFormCommandHandler).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(ShareInsightEmailCommandHandler).Assembly);
        });

        // Register shared MediatR pipeline behaviors (validation and logging)
        services.AddSharedBehaviors();

        return services;
    }

    /// <summary>
    /// Adds Swagger/OpenAPI documentation with JWT Bearer security.
    /// </summary>
    public static IServiceCollection AddContentSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum Content Service API",
                Version = "v1",
                Description = "Content and insights management service for Datum APIs"
            });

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
    public static IServiceCollection AddContentCors(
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
