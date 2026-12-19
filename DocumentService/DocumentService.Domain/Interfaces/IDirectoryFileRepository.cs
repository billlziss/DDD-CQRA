using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Interfaces;

/// <summary>
/// Repository interface for DirectoryFile entities.
/// </summary>
public interface IDirectoryFileRepository
{
    Task<DirectoryFile?> GetByIdAsync(DirectoryFileId id, CancellationToken ct = default);
    Task<IEnumerable<DirectoryFile>> GetByDirectoryIdAsync(DirectoryId directoryId, CancellationToken ct = default);
    Task<IEnumerable<DirectoryFile>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default);
    Task<IEnumerable<DirectoryFile>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    /// <summary>
    /// Performance: Gets files for multiple directories in a single query (prevents N+1).
    /// Returns a dictionary mapping DirectoryId to list of files.
    /// </summary>
    Task<Dictionary<DirectoryId, IEnumerable<DirectoryFile>>> GetByDirectoryIdsAsync(IEnumerable<DirectoryId> directoryIds, CancellationToken ct = default);
    Task AddAsync(DirectoryFile file, CancellationToken ct = default);
    Task UpdateAsync(DirectoryFile file, CancellationToken ct = default);
    Task DeleteAsync(DirectoryFile file, CancellationToken ct = default);
}
