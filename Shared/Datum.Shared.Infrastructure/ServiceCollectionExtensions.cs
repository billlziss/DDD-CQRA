using Datum.Shared.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Datum.Shared.Infrastructure;

/// <summary>
/// Extension methods for registering shared infrastructure services with the DI container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the shared domain event dispatcher.
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddSharedDomainEventDispatcher(this IServiceCollection services)
    {
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }
}
