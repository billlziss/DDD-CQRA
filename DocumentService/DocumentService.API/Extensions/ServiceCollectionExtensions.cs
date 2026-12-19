using Datum.Shared.Api.Authentication;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Behaviors;
using Datum.Shared.Domain;
using Datum.Shared.Infrastructure;
using DocumentService.Application.Commands.Agreement;
using DocumentService.Infrastructure.Context;
using DocumentService.Infrastructure.Extensions;
using FluentValidation;
using Microsoft.OpenApi.Models;

namespace DocumentService.API.Extensions;

/// <summary>
/// Extension methods for configuring DocumentService API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all DocumentService API layer services.
    /// </summary>
    public static IServiceCollection AddDocumentApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddDocumentServiceDbContext(configuration);
        services.AddDocumentRepositories();
        services.AddDocumentServices(configuration);

        // Domain event dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Authentication and Authorization via AuthService /validate endpoint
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
        services.AddHealthChecks()
            .AddDbContextCheck<DocumentServiceDbContext>("database");
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        services.AddDocumentSwagger();
        services.AddDocumentCors(configuration);

        return services;
    }

    /// <summary>
    /// Adds MediatR and FluentValidation services.
    /// </summary>
    public static IServiceCollection AddMediatRWithValidation(this IServiceCollection services)
    {
        // Register FluentValidation validators from Application assembly
        services.AddValidatorsFromAssemblyContaining<SignAgreementCommand>();

        // Register MediatR for CQRS pattern
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(SignAgreementCommandHandler).Assembly);
        });

        // Register shared MediatR pipeline behaviors (validation and logging)
        services.AddSharedBehaviors();

        return services;
    }

    /// <summary>
    /// Adds Swagger/OpenAPI documentation with JWT Bearer security.
    /// </summary>
    public static IServiceCollection AddDocumentSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum Document Service API",
                Version = "v1",
                Description = "Document vault and agreement management service for Datum APIs"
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
    public static IServiceCollection AddDocumentCors(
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
