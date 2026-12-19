using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace Datum.Shared.Caching;

/// <summary>
/// Extension methods for registering caching services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds ICacheService with IMemoryCache implementation.
    /// Also registers IMemoryCache if not already registered.
    /// </summary>
    public static IServiceCollection AddSharedCaching(this IServiceCollection services)
    {
        // Register IMemoryCache if not already registered
        if (!services.Any(x => x.ServiceType == typeof(IMemoryCache)))
        {
            services.AddMemoryCache();
        }

        // Register ICacheService
        services.AddSingleton<ICacheService, MemoryCacheService>();

        return services;
    }
}

