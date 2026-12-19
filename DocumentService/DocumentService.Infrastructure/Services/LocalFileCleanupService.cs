using DocumentService.Domain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Infrastructure.Services;

/// <summary>
/// Cleans up expired temporary files from local disk directories per tenant.
/// Migrated from datum_child_api CronController::index() (GET /v1/remove-temp-folder).
/// </summary>
public class LocalFileCleanupService : ILocalFileCleanupService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<LocalFileCleanupService> _logger;

    private static readonly string[] TempDirectoryPrefixes = { "confidential_agrement", "download_document" };

    public LocalFileCleanupService(
        IConfiguration configuration,
        ILogger<LocalFileCleanupService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<CleanupResult> CleanupExpiredFilesAsync(CancellationToken ct = default)
    {
        var result = new CleanupResult();

        var basePath = _configuration["Cleanup:LocalBasePath"];
        if (string.IsNullOrWhiteSpace(basePath))
        {
            _logger.LogInformation("Cleanup:LocalBasePath is not configured. Skipping local file cleanup");
            return result;
        }

        var maxAgeHours = _configuration.GetValue("Cleanup:MaxAgeHours", 24);
        var cutoff = DateTime.UtcNow.AddHours(-maxAgeHours);

        var tenantSiteUrls = _configuration.GetSection("Cleanup:TenantSiteUrls").Get<string[]>() ?? Array.Empty<string>();
        if (tenantSiteUrls.Length == 0)
        {
            _logger.LogInformation("No tenant site URLs configured for cleanup. Skipping local file cleanup");
            return result;
        }

        foreach (var siteUrl in tenantSiteUrls)
        {
            if (ct.IsCancellationRequested) break;

            foreach (var prefix in TempDirectoryPrefixes)
            {
                var directoryPath = Path.Combine(basePath, prefix, siteUrl);
                if (!Directory.Exists(directoryPath))
                {
                    _logger.LogDebug("Directory does not exist, skipping: {Path}", directoryPath);
                    continue;
                }

                await CleanupDirectoryAsync(directoryPath, cutoff, result, ct);
            }
        }

        _logger.LogInformation(
            "Local file cleanup completed. FilesDeleted={FilesDeleted}, Errors={Errors}",
            result.FilesDeleted, result.Errors);

        return result;
    }

    private Task CleanupDirectoryAsync(string directoryPath, DateTime cutoff, CleanupResult result, CancellationToken ct)
    {
        try
        {
            // Delete expired files
            foreach (var filePath in Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories))
            {
                if (ct.IsCancellationRequested) break;

                try
                {
                    var fileInfo = new FileInfo(filePath);
                    if (fileInfo.LastWriteTimeUtc < cutoff)
                    {
                        fileInfo.Delete();
                        result.FilesDeleted++;
                        _logger.LogDebug("Deleted expired file: {FilePath}", filePath);
                    }
                }
                catch (Exception ex)
                {
                    result.Errors++;
                    _logger.LogWarning(ex, "Failed to delete file: {FilePath}", filePath);
                }
            }

            // Delete empty subdirectories (bottom-up)
            foreach (var subDir in Directory.GetDirectories(directoryPath, "*", SearchOption.AllDirectories)
                         .OrderByDescending(d => d.Length))
            {
                if (ct.IsCancellationRequested) break;

                try
                {
                    if (Directory.Exists(subDir) && !Directory.EnumerateFileSystemEntries(subDir).Any())
                    {
                        Directory.Delete(subDir);
                        _logger.LogDebug("Deleted empty directory: {DirPath}", subDir);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete directory: {DirPath}", subDir);
                }
            }
        }
        catch (Exception ex)
        {
            result.Errors++;
            _logger.LogWarning(ex, "Failed to enumerate directory: {DirectoryPath}", directoryPath);
        }

        return Task.CompletedTask;
    }
}
