using Microsoft.Extensions.DependencyInjection;

namespace Datum.Shared.Api.CorrelationId;

/// <summary>
/// Extension methods for registering correlation ID services.
/// </summary>
public static class CorrelationIdServiceExtensions
{
    /// <summary>
    /// Adds correlation ID tracking services to the DI container.
    /// Registers ICorrelationIdProvider (scoped).
    /// </summary>
    public static IServiceCollection AddCorrelationIdTracking(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        // Register as scoped to ensure one instance per request
        services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();

        return services;
    }
}

