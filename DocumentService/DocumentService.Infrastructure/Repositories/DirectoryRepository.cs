using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using DocumentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure.Repositories;

public class DirectoryRepository : IDirectoryRepository
{
    private readonly DocumentServiceDbContext _context;

    public DirectoryRepository(DocumentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<DocumentDirectory?> GetByIdAsync(DirectoryId id, CancellationToken ct = default)
    {
        return await _context.Directories
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IEnumerable<DocumentDirectory>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.Directories
            .Where(x => x.PropertyId == propertyId && x.EntityStatusId == 1)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DocumentDirectory>> GetByPropertyIdAndAccessLevelAsync(
        int propertyId,
        DocumentAccessLevel accessLevel,
        CancellationToken ct = default)
    {
        return await _context.Directories
            .Where(x => x.PropertyId == propertyId
                && x.EntityStatusId == 1
                && x.AccessLevel <= accessLevel)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<DocumentDirectory>> GetChildrenAsync(DirectoryId parentId, CancellationToken ct = default)
    {
        return await _context.Directories
            .Where(x => x.ParentId == parentId.Value && x.EntityStatusId == 1)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }

    public async Task AddAsync(DocumentDirectory directory, CancellationToken ct = default)
    {
        _context.Directories.Add(directory);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(DocumentDirectory directory, CancellationToken ct = default)
    {
        _context.Directories.Update(directory);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(DocumentDirectory directory, CancellationToken ct = default)
    {
        directory.Delete();
        _context.Directories.Update(directory);
        await _context.SaveChangesAsync(ct);
    }
}
