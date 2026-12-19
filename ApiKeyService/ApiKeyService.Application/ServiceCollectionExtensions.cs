using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ApiKeyService.Application;

/// <summary>
/// Marker class for Application assembly. Used for MediatR handler registration.
/// </summary>
public sealed class ApplicationAssemblyMarker { }

/// <summary>
/// Extension methods for registering Application layer services.
///
/// This extension method registers all Application layer services with the dependency injection container.
/// Services registered here:
/// - IEndpointScopeMappingService: Service for retrieving required scopes for API endpoints (with caching)
/// - IScopeValidationService: Service for validating scope definitions
///
/// Dependencies:
/// - Requires Domain layer interfaces
/// - Infrastructure services (IApiKeyRepository, etc.) must be registered via AddInfrastructure() first
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Application layer services to the service collection.
    ///
    /// Prerequisites:
    /// - Infrastructure services must be registered via AddInfrastructure() before calling this method
    /// - Domain interfaces are automatically available when Domain project is referenced
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application services - Transient since they don't need to share state across requests
        services.AddTransient<IApiKeyAuthorizationService, ApiKeyAuthorizationService>();
        services.AddTransient<IApiKeyValidationService, ApiKeyValidationService>();
        services.AddTransient<IEndpointScopeMappingService, EndpointScopeMappingService>();
        services.AddTransient<IScopeValidationService, Services.ScopeValidationService>();

        return services;
    }
}

