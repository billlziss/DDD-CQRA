using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Entities;

/// <summary>
/// Represents a file within a document directory.
/// Maps to DatumDirectoryFile table.
/// </summary>
public sealed class DirectoryFile : Entity<DirectoryFileId>, IAuditable
{
    public DirectoryId DirectoryId { get; private set; } = null!;
    public int PropertyId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string? OriginalFileName { get; private set; }
    public string? BlobPath { get; private set; }
    public string? ContentType { get; private set; }
    public long? FileSize { get; private set; }
    public int SortOrder { get; private set; }
    public int EntityStatusId { get; private set; }
    public int? ConfigurationId { get; private set; }

    // Audit
    public int? CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Convenience properties
    public int Sort => SortOrder;
    public bool IsDeleted => EntityStatusId == 3;
    public string? DisplayName => OriginalFileName;
    public string? FileExtension => string.IsNullOrEmpty(FileName) ? null : Path.GetExtension(FileName);

    private DirectoryFile() { } // EF Core

    public static DirectoryFile Create(
        DirectoryId directoryId,
        int propertyId,
        string fileName,
        string? originalFileName = null,
        string? blobPath = null,
        string? contentType = null,
        long? fileSize = null,
        int? configurationId = null,
        int? createdBy = null)
    {
        return new DirectoryFile
        {
            Id = DirectoryFileId.Create(),
            DirectoryId = directoryId,
            PropertyId = propertyId,
            FileName = fileName,
            OriginalFileName = originalFileName ?? fileName,
            BlobPath = blobPath,
            ContentType = contentType,
            FileSize = fileSize,
            SortOrder = 0,
            EntityStatusId = 1,
            ConfigurationId = configurationId,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string? fileName = null,
        string? blobPath = null,
        int? sortOrder = null,
        int? updatedBy = null)
    {
        if (fileName != null) FileName = fileName;
        if (blobPath != null) BlobPath = blobPath;
        if (sortOrder.HasValue) SortOrder = sortOrder.Value;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete(int? deletedBy = null)
    {
        EntityStatusId = 3; // Deleted
        UpdatedBy = deletedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}
