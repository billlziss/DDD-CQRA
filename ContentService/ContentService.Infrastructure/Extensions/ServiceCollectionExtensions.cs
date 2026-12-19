using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;
using ContentService.Infrastructure.Repositories;
using ContentService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContentService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddContentServiceDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. " +
                "Please ensure it's set in Azure Key Vault as 'ConnectionStrings--DefaultConnection'.");
        }

        // Configure DbContext options builder action (reusable for both AddDbContext and AddPooledDbContextFactory)
        Action<DbContextOptionsBuilder> configureOptions = options =>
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
            
            // Performance: Disable change tracking for read-only queries
            // This reduces memory usage and improves performance
            // Note: Only use when you don't need to track changes
            // options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        };

        // Register DbContext as Scoped (one per HTTP request) - for normal dependency injection
        services.AddDbContext<ContentServiceDbContext>(configureOptions);

        // Manually register IDbContextFactory as Singleton with its own options configuration
        // This avoids the lifetime conflict: Singleton factory cannot depend on Scoped DbContextOptions
        // The factory creates its own DbContextOptions internally, independent of the scoped registration
        services.AddSingleton<IDbContextFactory<ContentServiceDbContext>>(serviceProvider =>
        {
            var optionsBuilder = new DbContextOptionsBuilder<ContentServiceDbContext>();
            configureOptions(optionsBuilder);
            var options = optionsBuilder.Options;
            return new ContentServiceDbContextFactory(options);
        });

        return services;
    }

    public static IServiceCollection AddContentRepositories(this IServiceCollection services)
    {
        services.AddScoped<IInsightRepository, InsightRepository>();
        services.AddScoped<IInsightPageTrackingRepository, InsightPageTrackingRepository>();
        services.AddScoped<IInsightDocumentTrackingRepository, InsightDocumentTrackingRepository>();
        services.AddScoped<IInsightPageAccessRepository, InsightPageAccessRepository>();
        services.AddScoped<IInsightsPageTrackHistoryRepository, InsightsPageTrackHistoryRepository>();
        services.AddTransient<ContentService.Infrastructure.Http.CorrelationIdDelegatingHandler>();
        services.AddHttpClient<IAuthServiceConfigurationClient, AuthServiceConfigurationClient>((sp, client) =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var baseUrl = config["Microservices:AuthService:BaseUrl"];
            if (!string.IsNullOrWhiteSpace(baseUrl))
                client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddHttpMessageHandler<ContentService.Infrastructure.Http.CorrelationIdDelegatingHandler>()
        .AddStandardResilienceHandler();
        services.AddScoped<IStaticDataRepository, StaticDataRepository>();
        services.AddScoped<INewsletterRepository, NewsletterRepository>();
        services.AddScoped<IContactFormSubmissionRepository, ContactFormSubmissionRepository>();
        services.AddSingleton<IHashIdService, HashIdService>();
        
        // Performance: Email notification service (async/non-blocking)
        services.AddScoped<ContentService.Application.Commands.ContactForm.IEmailNotificationService, 
            ContentService.Application.Commands.ContactForm.EmailNotificationService>();

        return services;
    }
}
