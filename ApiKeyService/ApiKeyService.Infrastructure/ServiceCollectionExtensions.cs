using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Infrastructure.Settings;
using ApiKeyService.Infrastructure.Context;
using ApiKeyService.Infrastructure.Repositories;
using ApiKeyService.Infrastructure.Seeding;
using ApiKeyService.Infrastructure.Services;
using Datum.Shared.Caching;
using Datum.Shared.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ApiKeyService.Infrastructure;

/// <summary>
/// Marker class for Infrastructure assembly. Used for MediatR handler registration.
/// </summary>
public sealed class InfrastructureAssemblyMarker { }

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all Infrastructure layer services including database, repositories,
    /// caching, and event handlers.
    ///
    /// Note: Application layer services must be registered separately via AddApplication().
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. " +
                "Please ensure it's set in Azure Key Vault as 'ConnectionStrings--DefaultConnection'.");
        }
        
        services.AddDbContext<ApiKeyServiceDbContext>(options =>
            options.UseSqlServer(connectionString));
        
        // Register ISaveChanges (DbContext implements it)
        services.AddScoped<ISaveChanges>(sp => sp.GetRequiredService<ApiKeyServiceDbContext>());

        // Database seeder
        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

        // Repositories
        services.AddScoped<IApiKeyRepository, ApiKeyRepository>();
        services.AddScoped<IScopeActionRepository, ScopeActionRepository>();
        services.AddScoped<IScopeResourceRepository, ScopeResourceRepository>();
        services.AddScoped<IScopeDefinitionRepository, ScopeDefinitionRepository>();
        
        // Register base repository first, then wrap with caching decorator
        services.AddScoped<EndpointScopeMappingRepository>();
        services.AddScoped<IEndpointScopeMappingRepository>(sp =>
        {
            var repository = sp.GetRequiredService<EndpointScopeMappingRepository>();
            var cache = sp.GetRequiredService<ICacheService>();
            var logger = sp.GetRequiredService<ILogger<CachedEndpointScopeMappingRepository>>();
            return new CachedEndpointScopeMappingRepository(repository, cache, logger);
        });

        // Shared caching service (must be registered before services that depend on it)
        services.AddSharedCaching();

        // Infrastructure services - ApiKeyConfig with validation
        // Bind non-secret settings from appsettings, secrets from Key Vault (same pattern as datum_api)
        services.Configure<ApiKeyConfig>(options =>
        {
            configuration.GetSection(ApiKeyConfig.SectionName).Bind(options);
            // Salt comes from Key Vault under Authentication:ApiKeySalt (same as datum_api JwtConfig.KeyVaultSectionName)
            var saltFromKeyVault = configuration[$"{ApiKeyConfig.KeyVaultSectionName}:{ApiKeyConfig.KeyVaultApiKeySalt}"];
            if (!string.IsNullOrEmpty(saltFromKeyVault))
            {
                options.Salt = saltFromKeyVault;
            }
        });
        services.AddSingleton<IValidateOptions<ApiKeyConfig>, ApiKeyConfigValidator>();
        services.AddSingleton<IApiKeyHashingService, ApiKeyHashingService>();
        services.AddSingleton<IApiKeyValidationCache, ApiKeyValidationCache>();
        services.AddSingleton<IApiKeyUsageTracker, ApiKeyUsageTracker>();
        services.AddSharedDomainEventDispatcher();

        // Health checks
        services.AddHealthChecks()
            .AddDbContextCheck<ApiKeyServiceDbContext>()
            .AddCheck<DatabaseHealthCheck>("database-migrations");

        return services;
    }

    /// <summary>
    /// Gets the Infrastructure assembly for MediatR handler registration.
    /// Use typeof(InfrastructureAssemblyMarker).Assembly instead of exposing internal types.
    /// </summary>
    public static System.Reflection.Assembly GetInfrastructureAssembly() =>
        typeof(InfrastructureAssemblyMarker).Assembly;
}

