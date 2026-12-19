using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using DocumentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure.Repositories;

public class DocumentDownloadRepository : IDocumentDownloadRepository
{
    private readonly DocumentServiceDbContext _context;

    public DocumentDownloadRepository(DocumentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<DocumentDownload?> GetByIdAsync(DocumentDownloadId id, CancellationToken ct = default)
    {
        return await _context.DocumentDownloads
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IEnumerable<DocumentDownload>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.DocumentDownloads
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.DownloadDateTime)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DocumentDownload>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.DocumentDownloads
            .Where(x => x.PropertyId == propertyId)
            .OrderByDescending(x => x.DownloadDateTime)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DocumentDownload>> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.DocumentDownloads
            .Where(x => x.UserId == userId && x.PropertyId == propertyId)
            .OrderByDescending(x => x.DownloadDateTime)
            .ToListAsync(ct);
    }

    public async Task<int> GetDownloadCountAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.DocumentDownloads
            .CountAsync(x => x.PropertyId == propertyId, ct);
    }

    public async Task<(IEnumerable<DocumentDownload> Downloads, int TotalCount)> GetPagedAsync(
        int? propertyId,
        int? userId,
        string? documentType,
        DateTime? fromDate,
        DateTime? toDate,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _context.DocumentDownloads.AsQueryable();

        if (propertyId.HasValue)
            query = query.Where(x => x.PropertyId == propertyId.Value);

        if (userId.HasValue)
            query = query.Where(x => x.UserId == userId.Value);

        if (!string.IsNullOrEmpty(documentType))
            query = query.Where(x => x.DocumentType.ToString() == documentType);

        if (fromDate.HasValue)
            query = query.Where(x => x.DownloadDateTime >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.DownloadDateTime <= toDate.Value);

        var totalCount = await query.CountAsync(ct);

        var downloads = await query
            .OrderByDescending(x => x.DownloadDateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (downloads, totalCount);
    }

    public async Task AddAsync(DocumentDownload download, CancellationToken ct = default)
    {
        _context.DocumentDownloads.Add(download);
        await _context.SaveChangesAsync(ct);
    }

    public async Task AddRangeAsync(IEnumerable<DocumentDownload> downloads, CancellationToken ct = default)
    {
        _context.DocumentDownloads.AddRange(downloads);
        await _context.SaveChangesAsync(ct);
    }
}
