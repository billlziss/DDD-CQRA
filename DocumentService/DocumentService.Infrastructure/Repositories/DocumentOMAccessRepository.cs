using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using DocumentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure.Repositories;

public class DocumentOMAccessRepository : IDocumentOMAccessRepository
{
    private readonly DocumentServiceDbContext _context;

    public DocumentOMAccessRepository(DocumentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<DocumentOMAccess?> GetByIdAsync(DocumentOMAccessId id, CancellationToken ct = default)
    {
        return await _context.DocumentOMAccesses
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<DocumentOMAccess?> GetByUserAndDirectoryAsync(int userId, DirectoryId directoryId, CancellationToken ct = default)
    {
        return await _context.DocumentOMAccesses
            .FirstOrDefaultAsync(x => x.UserId == userId && x.DirectoryId == directoryId, ct);
    }

    public async Task<IEnumerable<DocumentOMAccess>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.DocumentOMAccesses
            .Where(x => x.UserId == userId)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DocumentOMAccess>> GetByDirectoryIdAsync(DirectoryId directoryId, CancellationToken ct = default)
    {
        return await _context.DocumentOMAccesses
            .Where(x => x.DirectoryId == directoryId)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DocumentOMAccess>> GetByUserAndDirectoriesAsync(int userId, IEnumerable<DirectoryId> directoryIds, CancellationToken ct = default)
    {
        var ids = directoryIds.ToList();
        return await _context.DocumentOMAccesses
            .Where(x => x.UserId == userId && ids.Contains(x.DirectoryId))
            .ToListAsync(ct);
    }

    /// <summary>
    /// Performance: Gets OM access for multiple directories in a single query (prevents N+1).
    /// </summary>
    public async Task<Dictionary<DirectoryId, IEnumerable<DocumentOMAccess>>> GetByDirectoryIdsAsync(
        IEnumerable<DirectoryId> directoryIds,
        CancellationToken ct = default)
    {
        var idsList = directoryIds.ToList();
        if (!idsList.Any())
        {
            return new Dictionary<DirectoryId, IEnumerable<DocumentOMAccess>>();
        }

        // Single query to get all access records for all directories
        var allAccess = await _context.DocumentOMAccesses
            .Where(x => idsList.Contains(x.DirectoryId))
            .ToListAsync(ct);

        // Group by directory ID
        return allAccess
            .GroupBy(a => a.DirectoryId)
            .ToDictionary(g => g.Key, g => g.AsEnumerable());
    }

    public async Task<IEnumerable<DocumentOMAccess>> GetPendingRequestsAsync(DirectoryId directoryId, CancellationToken ct = default)
    {
        return await _context.DocumentOMAccesses
            .Where(x => x.DirectoryId == directoryId && x.Access == AccessRequestStatus.Requested)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task AddAsync(DocumentOMAccess access, CancellationToken ct = default)
    {
        _context.DocumentOMAccesses.Add(access);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(DocumentOMAccess access, CancellationToken ct = default)
    {
        _context.DocumentOMAccesses.Update(access);
        await _context.SaveChangesAsync(ct);
    }

    public async Task AddHistoryAsync(DocumentOMAccessHistory history, CancellationToken ct = default)
    {
        _context.DocumentOMAccessHistories.Add(history);
        await _context.SaveChangesAsync(ct);
    }
}
