namespace DocumentService.Domain.Services;

/// <summary>
/// Service interface for cleaning up expired temporary files from local disk.
/// </summary>
public interface ILocalFileCleanupService
{
    Task<CleanupResult> CleanupExpiredFilesAsync(CancellationToken ct = default);
}

/// <summary>
/// Result of a local file cleanup operation.
/// </summary>
public class CleanupResult
{
    public int FilesDeleted { get; set; }
    public int Errors { get; set; }
}
