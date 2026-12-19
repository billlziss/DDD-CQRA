using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using DocumentService.Infrastructure.Context;
using DocumentService.Infrastructure.Repositories;
using DocumentService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentService.Infrastructure.Extensions;

/// <summary>
/// Extension methods for configuring DocumentService Infrastructure services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the DocumentService DbContext with SQL Server configuration.
    /// </summary>
    public static IServiceCollection AddDocumentServiceDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DocumentDatabase")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' or 'DocumentDatabase' is not configured. " +
                "Please ensure it's set in Azure Key Vault as 'ConnectionStrings--DefaultConnection'.");
        }

        services.AddDbContext<DocumentServiceDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(30);
            });
        });

        return services;
    }

    /// <summary>
    /// Adds all DocumentService repository implementations.
    /// </summary>
    public static IServiceCollection AddDocumentRepositories(this IServiceCollection services)
    {
        services.AddScoped<IDirectoryRepository, DirectoryRepository>();
        services.AddScoped<IDirectoryFileRepository, DirectoryFileRepository>();
        services.AddScoped<IAgreementRepository, AgreementRepository>();
        services.AddScoped<IDocumentOMAccessRepository, DocumentOMAccessRepository>();
        services.AddScoped<IUserPropertyRelationshipRepository, UserPropertyRelationshipRepository>();
        services.AddScoped<IDocumentDownloadRepository, DocumentDownloadRepository>();

        return services;
    }

    /// <summary>
    /// Adds DocumentService-specific services (Blob storage, PDF generation, etc.).
    /// </summary>
    public static IServiceCollection AddDocumentServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Azure Blob Storage service
        services.AddScoped<IBlobStorageService, AzureBlobStorageService>();

        // OpenAI PDF extraction service
        services.AddHttpClient<IPdfAiExtractionService, OpenAiPdfExtractionService>();

        // Local file cleanup service (temp file maintenance)
        services.AddScoped<ILocalFileCleanupService, LocalFileCleanupService>();

        return services;
    }
}
