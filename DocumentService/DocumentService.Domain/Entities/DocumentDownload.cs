using Datum.Shared.Domain.Abstractions;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Entities;

/// <summary>
/// Tracks document downloads for audit purposes.
/// Maps to DocumentVault table.
/// </summary>
public sealed class DocumentDownload : Entity<DocumentDownloadId>
{
    public int PropertyId { get; private set; }
    public int UserId { get; private set; }
    public DirectoryFileId? DirectoryFileId { get; private set; }
    public string? FilePath { get; private set; }
    public string DocumentType { get; private set; } = string.Empty; // OM, DD, Public, High
    public DateTime DownloadDateTime { get; private set; }
    public int? ConfigurationId { get; private set; }
    public int? HostedConfigurationId { get; private set; }
    public string? UserIpAddress { get; private set; }
    public DeviceType DeviceType { get; private set; }

    // Multiple file IDs tracking (comma-separated in legacy system)
    public string? FileIdsString { get; private set; }

    // Convenience properties
    public DateTime CreatedAt => DownloadDateTime;
    public List<int>? FileIds
    {
        get
        {
            if (string.IsNullOrEmpty(FileIdsString))
                return DirectoryFileId != null ? new List<int> { DirectoryFileId.Value } : null;

            return FileIdsString.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                .Where(id => id > 0)
                .ToList();
        }
    }

    private DocumentDownload() { } // EF Core

    public static DocumentDownload Create(
        int propertyId,
        int userId,
        string documentType,
        DirectoryFileId? directoryFileId = null,
        string? filePath = null,
        int? configurationId = null,
        int? hostedConfigurationId = null,
        string? userIpAddress = null,
        DeviceType deviceType = DeviceType.Desktop)
    {
        return new DocumentDownload
        {
            Id = DocumentDownloadId.Create(),
            PropertyId = propertyId,
            UserId = userId,
            DocumentType = documentType,
            DirectoryFileId = directoryFileId,
            FilePath = filePath,
            DownloadDateTime = DateTime.UtcNow,
            ConfigurationId = configurationId,
            HostedConfigurationId = hostedConfigurationId,
            UserIpAddress = userIpAddress,
            DeviceType = deviceType
        };
    }
}
