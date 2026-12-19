namespace DocumentService.Domain.Services;

/// <summary>
/// Service interface for Azure Blob Storage operations.
/// </summary>
public interface IBlobStorageService
{
    /// <summary>
    /// Uploads a file to blob storage.
    /// </summary>
    Task<string> UploadAsync(
        string containerName,
        string blobPath,
        Stream content,
        string contentType,
        CancellationToken ct = default);

    /// <summary>
    /// Downloads a file from blob storage.
    /// </summary>
    Task<Stream?> DownloadAsync(
        string containerName,
        string blobPath,
        CancellationToken ct = default);

    /// <summary>
    /// Gets a SAS URL for temporary access to a blob.
    /// </summary>
    Task<string> GetSasUrlAsync(
        string containerName,
        string blobPath,
        TimeSpan expiresIn,
        CancellationToken ct = default);

    /// <summary>
    /// Deletes a file from blob storage.
    /// </summary>
    Task<bool> DeleteAsync(
        string containerName,
        string blobPath,
        CancellationToken ct = default);

    /// <summary>
    /// Checks if a blob exists.
    /// </summary>
    Task<bool> ExistsAsync(
        string containerName,
        string blobPath,
        CancellationToken ct = default);

    /// <summary>
    /// Lists all blobs in a container/directory.
    /// </summary>
    Task<IEnumerable<BlobInfo>> ListBlobsAsync(
        string containerName,
        string? prefix = null,
        CancellationToken ct = default);

    /// <summary>
    /// Creates a zip file from multiple blobs.
    /// </summary>
    Task<Stream> CreateZipAsync(
        string containerName,
        IEnumerable<string> blobPaths,
        CancellationToken ct = default);
}

/// <summary>
/// Information about a blob.
/// </summary>
public class BlobInfo
{
    public string Name { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public long? Size { get; set; }
    public DateTimeOffset? LastModified { get; set; }
    public bool IsDirectory { get; set; }
}
