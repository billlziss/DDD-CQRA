using Datum.Shared.Api;
using DocumentService.Domain.Services;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Maintenance;

/// <summary>
/// Command to clean up expired temporary files from blob storage and local disk.
/// Migrated from datum_child_api CronController::index() (GET /v1/remove-temp-folder).
/// </summary>
public class CleanupTempFilesCommand : IRequest<Result<CleanupTempFilesResponse>>
{
}

public class CleanupTempFilesResponse
{
    public int BlobsDeleted { get; set; }
    public int LocalFilesDeleted { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class CleanupTempFilesCommandHandler : IRequestHandler<CleanupTempFilesCommand, Result<CleanupTempFilesResponse>>
{
    private readonly IBlobStorageService _blobStorageService;
    private readonly ILocalFileCleanupService _localFileCleanupService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CleanupTempFilesCommandHandler> _logger;

    public CleanupTempFilesCommandHandler(
        IBlobStorageService blobStorageService,
        ILocalFileCleanupService localFileCleanupService,
        IConfiguration configuration,
        ILogger<CleanupTempFilesCommandHandler> logger)
    {
        _blobStorageService = blobStorageService;
        _localFileCleanupService = localFileCleanupService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<CleanupTempFilesResponse>> Handle(CleanupTempFilesCommand request, CancellationToken ct)
    {
        var response = new CleanupTempFilesResponse();

        // Blob cleanup: delete expired temp-zips/ blobs
        await CleanupBlobsAsync(response, ct);

        // Local disk cleanup: delete expired files from tenant directories
        await CleanupLocalFilesAsync(response, ct);

        _logger.LogInformation(
            "Temp file cleanup completed. BlobsDeleted={BlobsDeleted}, LocalFilesDeleted={LocalFilesDeleted}, Errors={ErrorCount}",
            response.BlobsDeleted, response.LocalFilesDeleted, response.Errors.Count);

        return Result<CleanupTempFilesResponse>.Success(response);
    }

    private async Task CleanupBlobsAsync(CleanupTempFilesResponse response, CancellationToken ct)
    {
        try
        {
            var containerName = _configuration["AzureStorage:DocumentContainer"] ?? "documents";
            var blobTempPrefix = _configuration["Cleanup:BlobTempPrefix"] ?? "temp-zips/";
            var maxAgeHours = _configuration.GetValue("Cleanup:MaxAgeHours", 24);
            var cutoff = DateTimeOffset.UtcNow.AddHours(-maxAgeHours);

            _logger.LogInformation(
                "Starting blob cleanup. Container={Container}, Prefix={Prefix}, MaxAgeHours={MaxAge}",
                containerName, blobTempPrefix, maxAgeHours);

            var blobs = await _blobStorageService.ListBlobsAsync(containerName, blobTempPrefix, ct);

            foreach (var blob in blobs)
            {
                if (ct.IsCancellationRequested) break;

                if (blob.IsDirectory) continue;

                if (blob.LastModified.HasValue && blob.LastModified.Value < cutoff)
                {
                    try
                    {
                        var deleted = await _blobStorageService.DeleteAsync(containerName, blob.Name, ct);
                        if (deleted)
                        {
                            response.BlobsDeleted++;
                            _logger.LogDebug("Deleted expired blob: {BlobName}", blob.Name);
                        }
                    }
                    catch (Exception ex)
                    {
                        var error = $"Failed to delete blob {blob.Name}: {ex.Message}";
                        response.Errors.Add(error);
                        _logger.LogWarning(ex, "Failed to delete blob: {BlobName}", blob.Name);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            var error = $"Blob cleanup failed: {ex.Message}";
            response.Errors.Add(error);
            _logger.LogError(ex, "Blob cleanup failed");
        }
    }

    private async Task CleanupLocalFilesAsync(CleanupTempFilesResponse response, CancellationToken ct)
    {
        try
        {
            var localResult = await _localFileCleanupService.CleanupExpiredFilesAsync(ct);
            response.LocalFilesDeleted = localResult.FilesDeleted;

            if (localResult.Errors > 0)
            {
                response.Errors.Add($"Local file cleanup encountered {localResult.Errors} error(s)");
            }
        }
        catch (Exception ex)
        {
            var error = $"Local file cleanup failed: {ex.Message}";
            response.Errors.Add(error);
            _logger.LogError(ex, "Local file cleanup failed");
        }
    }
}
