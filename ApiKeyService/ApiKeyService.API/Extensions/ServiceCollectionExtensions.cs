using ApiKeyService.API.Authentication;
using ApiKeyService.API.Authorization;
using ApiKeyService.Application;
using ApiKeyService.Application.Services;
using ApiKeyService.Infrastructure;
using Datum.Shared.Api.Authentication;
using Datum.Shared.Api.Configuration;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiKeyService.API.Extensions;

/// <summary>
/// Extension methods for configuring API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds MediatR and FluentValidation services.
    /// Uses marker classes to avoid exposing internal implementation types.
    /// </summary>
    public static IServiceCollection AddMediatRWithValidation(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(InfrastructureAssemblyMarker).Assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        });

        services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

        return services;
    }

    /// <summary>
    /// Adds authentication services (API Key required, JWT Bearer optional).
    /// JWT Bearer authentication validates tokens by calling AuthService's /api/auth/validate endpoint.
    /// This maintains proper microservice boundaries - AuthService is the authority for JWT tokens.
    /// </summary>
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        // Register local API key validator (ApiKeyService validates keys via its own database)
        services.AddScoped<IApiKeyValidator, MediatRApiKeyValidator>();

        var authBuilder = services.AddAuthentication(options =>
        {
            // Default to API Key (primary authentication method)
            options.DefaultAuthenticateScheme = ApiKeyAuthenticationOptions.DefaultScheme;
            options.DefaultChallengeScheme = ApiKeyAuthenticationOptions.DefaultScheme;
        });

        // Always add API Key authentication (required)
        authBuilder.AddApiKey(options =>
        {
            options.Realm = "ApiKey Service";
        });

        // Add JWT Bearer authentication via AuthService (optional)
        // Only enabled if AuthService base URL is configured
        // Use type-safe configuration with fallback to legacy format for backward compatibility
        var microservicesConfig = configuration.GetSection(MicroservicesConfig.SectionName).Get<MicroservicesConfig>();
        var authServiceBaseUrl = microservicesConfig?.AuthService?.BaseUrl 
            ?? configuration["Microservices:AuthService:BaseUrl"] 
            ?? configuration["AuthService:BaseUrl"];
        var authServiceTimeout = microservicesConfig?.AuthService?.GetTimeout() ?? TimeSpan.FromSeconds(30);
        
        if (!string.IsNullOrEmpty(authServiceBaseUrl))
        {
            // Register HttpClient for JWT Bearer authentication handler with base address
            services.AddHttpClient(nameof(JwtBearerAuthenticationHandler), client =>
            {
                client.BaseAddress = new Uri(authServiceBaseUrl.TrimEnd('/'));
                client.Timeout = authServiceTimeout;
            });

            authBuilder.AddJwtBearerViaAuthService(options =>
            {
                options.AuthServiceBaseUrl = authServiceBaseUrl;
                options.Realm = "ApiKey Service";
            });
        }

        return services;
    }

    /// <summary>
    /// Adds authorization services with dynamic scope requirements.
    /// Default policy requires API Key authentication (primary use case).
    /// JWT Bearer is optional - only added to policy if JWT is configured.
    /// </summary>
    public static IServiceCollection AddApiAuthorization(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAuthorizationHandler, DynamicScopeAuthorizationHandler>();
        
        services.AddAuthorization(options =>
        {
            // Build list of authentication schemes dynamically
            var schemes = new List<string> { ApiKeyAuthenticationOptions.DefaultScheme };
            
            // Add JWT Bearer only if AuthService base URL is configured
            // Use type-safe configuration with fallback to legacy format for backward compatibility
            var microservicesConfig = configuration.GetSection(MicroservicesConfig.SectionName).Get<MicroservicesConfig>();
            var authServiceBaseUrl = microservicesConfig?.AuthService?.BaseUrl 
                ?? configuration["Microservices:AuthService:BaseUrl"] 
                ?? configuration["AuthService:BaseUrl"];
            if (!string.IsNullOrEmpty(authServiceBaseUrl))
            {
                schemes.Add(JwtBearerAuthenticationOptions.DefaultScheme);
            }

            // Default policy with dynamic scope requirement
            // Only requires API Key (primary), but accepts JWT Bearer if configured
            var policyBuilder = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new DynamicScopeRequirement());
            
            // Add all available authentication schemes
            foreach (var scheme in schemes)
            {
                policyBuilder.AddAuthenticationSchemes(scheme);
            }
            
            options.DefaultPolicy = policyBuilder.Build();

            // Admin-only policy
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        return services;
    }

    /// <summary>
    /// Adds API-specific services.
    /// </summary>
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddScoped<IUserContextService, ApiKeyService.API.Services.UserContextService>();
        services.AddSingleton<ApiKeyService.API.Services.IExceptionMapper, ApiKeyService.API.Services.ExceptionMapper>();
        services.AddHttpContextAccessor();

        return services;
    }

    /// <summary>
    /// Adds all API layer services (MediatR, Validation, Infrastructure, Application, Authentication, Authorization).
    /// </summary>
    public static IServiceCollection AddApiLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCorrelationIdTracking();
        services.AddMediatRWithValidation();
        services.AddInfrastructure(configuration);
        services.AddApplication();
        services.AddApiServices();
        services.AddApiAuthentication(configuration);
        services.AddApiAuthorization(configuration);
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}

