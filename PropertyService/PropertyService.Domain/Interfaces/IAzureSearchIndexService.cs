namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Service interface for Azure AI Search indexing operations.
/// </summary>
public interface IAzureSearchIndexService
{
    /// <summary>
    /// Uploads modified properties to Azure AI Search index.
    /// </summary>
    Task<IndexUploadResult> UploadPropertiesToIndexAsync(int configurationId, CancellationToken ct = default);

    /// <summary>
    /// Uploads modified users to Azure AI Search index.
    /// </summary>
    Task<IndexUploadResult> UploadUsersToIndexAsync(int configurationId, CancellationToken ct = default);
}

/// <summary>
/// Result of an index upload operation.
/// </summary>
public class IndexUploadResult
{
    public bool Success { get; set; }
    public int UploadedRecords { get; set; }
    public List<IndexUploadFailure> FailedRecords { get; set; } = new();
    public double SyncDurationSeconds { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Details of a failed index upload.
/// </summary>
public class IndexUploadFailure
{
    public int Page { get; set; }
    public int RecordIndex { get; set; }
    public int StatusCode { get; set; }
    public string? Error { get; set; }
}
