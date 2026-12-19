using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using DocumentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure.Repositories;

public class DirectoryFileRepository : IDirectoryFileRepository
{
    private readonly DocumentServiceDbContext _context;

    public DirectoryFileRepository(DocumentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<DirectoryFile?> GetByIdAsync(DirectoryFileId id, CancellationToken ct = default)
    {
        return await _context.DirectoryFiles
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IEnumerable<DirectoryFile>> GetByDirectoryIdAsync(DirectoryId directoryId, CancellationToken ct = default)
    {
        return await _context.DirectoryFiles
            .Where(x => x.DirectoryId == directoryId && x.EntityStatusId == 1)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DirectoryFile>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.DirectoryFiles
            .Where(x => x.PropertyId == propertyId && x.EntityStatusId == 1)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DirectoryFile>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        return await _context.DirectoryFiles
            .Where(x => idList.Contains(x.Id.Value) && x.EntityStatusId == 1)
            .ToListAsync(ct);
    }

    /// <summary>
    /// Performance: Gets files for multiple directories in a single query (prevents N+1).
    /// </summary>
    public async Task<Dictionary<DirectoryId, IEnumerable<DirectoryFile>>> GetByDirectoryIdsAsync(
        IEnumerable<DirectoryId> directoryIds,
        CancellationToken ct = default)
    {
        var idsList = directoryIds.ToList();
        if (!idsList.Any())
        {
            return new Dictionary<DirectoryId, IEnumerable<DirectoryFile>>();
        }

        // Single query to get all files for all directories
        var allFiles = await _context.DirectoryFiles
            .Where(x => idsList.Contains(x.DirectoryId) && x.EntityStatusId == 1)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);

        // Group by directory ID
        return allFiles
            .GroupBy(f => f.DirectoryId)
            .ToDictionary(g => g.Key, g => g.AsEnumerable());
    }

    public async Task AddAsync(DirectoryFile file, CancellationToken ct = default)
    {
        _context.DirectoryFiles.Add(file);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(DirectoryFile file, CancellationToken ct = default)
    {
        _context.DirectoryFiles.Update(file);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(DirectoryFile file, CancellationToken ct = default)
    {
        file.Delete();
        _context.DirectoryFiles.Update(file);
        await _context.SaveChangesAsync(ct);
    }
}
