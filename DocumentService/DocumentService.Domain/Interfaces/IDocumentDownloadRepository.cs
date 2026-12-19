using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Interfaces;

/// <summary>
/// Repository interface for DocumentDownload tracking entities.
/// </summary>
public interface IDocumentDownloadRepository
{
    Task<DocumentDownload?> GetByIdAsync(DocumentDownloadId id, CancellationToken ct = default);
    Task<IEnumerable<DocumentDownload>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<IEnumerable<DocumentDownload>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default);
    Task<IEnumerable<DocumentDownload>> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default);
    Task<int> GetDownloadCountAsync(int propertyId, CancellationToken ct = default);
    Task<(IEnumerable<DocumentDownload> Downloads, int TotalCount)> GetPagedAsync(
        int? propertyId,
        int? userId,
        string? documentType,
        DateTime? fromDate,
        DateTime? toDate,
        int page,
        int pageSize,
        CancellationToken ct = default);
    Task AddAsync(DocumentDownload download, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<DocumentDownload> downloads, CancellationToken ct = default);
}
