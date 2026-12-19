using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using PropertyService.Infrastructure.Repositories;
using PropertyService.Infrastructure.Seeding;
using PropertyService.Infrastructure.Services;
using Datum.Shared.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace PropertyService.Infrastructure.Extensions;

/// <summary>
/// Extension methods for registering PropertyService infrastructure services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds PropertyServiceDbContext to the service collection with proper configuration.
    /// </summary>
    public static IServiceCollection AddPropertyServiceDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. " +
                "Please ensure it's set in appsettings.json or Azure Key Vault.");
        }

        services.AddDbContext<PropertyServiceDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    // Performance: Connection pooling is enabled by default in EF Core
                    // Configure retry on failure for transient errors
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                    
                    // Performance: Command timeout (default is 30 seconds)
                    // Adjust based on query complexity
                    sqlOptions.CommandTimeout(30);
                });

            // Log SQL queries in Development only
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                options.LogTo(Console.WriteLine, LogLevel.Information);
            }
        });

        return services;
    }

    /// <summary>
    /// Registers PropertyService repositories.
    /// </summary>
    public static IServiceCollection AddPropertyRepositories(this IServiceCollection services)
    {
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IFavoritePropertyRepository, FavoritePropertyRepository>();
        services.AddScoped<IPropertyPageViewRepository, PropertyPageViewRepository>();
        services.AddScoped<IListingPageAccessRepository, ListingPageAccessRepository>();
        services.AddScoped<IUserNotificationRepository, UserNotificationRepository>();
        services.AddScoped<IDocumentVaultListingPageAccessRepository, DocumentVaultListingPageAccessRepository>();
        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();
        
        // Agent repositories
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<IPropertyAgentRepository, PropertyAgentRepository>();
        services.AddScoped<ITeamSubCategoryRepository, TeamSubCategoryRepository>();
        
        // Property Highlights repository
        services.AddScoped<IPropertyHighlightsRepository, PropertyHighlightsRepository>();
        
        // Tour Request repository
        services.AddScoped<ITourRequestRepository, TourRequestRepository>();
        
        return services;
    }

    /// <summary>
    /// Registers PropertyService application services (email, etc.).
    /// </summary>
    public static IServiceCollection AddPropertyApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<PropertyService.Domain.Services.IEmailService, PropertyService.Infrastructure.Services.SendGridEmailService>();
        services.AddScoped<PropertyService.Domain.Interfaces.IPressReleaseService, PropertyService.Infrastructure.Services.PressReleaseService>();
        
        // Register UserInfoService with HttpClient configured for AuthService — fail fast at startup if URL is missing
        var authServiceBaseUrl = configuration["Microservices:AuthService:BaseUrl"]
            ?? configuration["AuthService:BaseUrl"];

        if (string.IsNullOrWhiteSpace(authServiceBaseUrl))
            throw new InvalidOperationException(
                "AuthService base URL is not configured. " +
                "Please set 'Microservices:AuthService:BaseUrl' in configuration or Azure Key Vault.");

        services.AddTransient<PropertyService.Infrastructure.Http.CorrelationIdDelegatingHandler>();
        services.AddHttpClient<PropertyService.Domain.Services.IUserInfoService, PropertyService.Infrastructure.Services.AuthServiceUserInfoService>(client =>
        {
            client.BaseAddress = new Uri(authServiceBaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddHttpMessageHandler<PropertyService.Infrastructure.Http.CorrelationIdDelegatingHandler>()
        .AddStandardResilienceHandler();
        
        return services;
    }

    /// <summary>
    /// Registers Azure Search Index Service.
    /// </summary>
    public static IServiceCollection AddAzureSearchIndexService(this IServiceCollection services)
    {
        services.AddHttpClient<IAzureSearchIndexService, AzureSearchIndexService>();
        return services;
    }
}

