using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StaticDataService.Domain.Interfaces;
using StaticDataService.Infrastructure.Context;
using StaticDataService.Infrastructure.Repositories;

namespace StaticDataService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStaticDataDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. " +
                "Please ensure it's set in Azure Key Vault as 'ConnectionStrings--DefaultConnection'.");

        services.AddDbContextFactory<StaticDataDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null);
                sql.CommandTimeout(30);
            }));

        return services;
    }

    public static IServiceCollection AddStaticDataRepositories(this IServiceCollection services)
    {
        services.AddScoped<IStaticDataRepository, StaticDataRepository>();
        return services;
    }
}
