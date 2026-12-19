using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Interfaces;

/// <summary>
/// Repository interface for DocumentOMAccess entities.
/// </summary>
public interface IDocumentOMAccessRepository
{
    Task<DocumentOMAccess?> GetByIdAsync(DocumentOMAccessId id, CancellationToken ct = default);
    Task<DocumentOMAccess?> GetByUserAndDirectoryAsync(int userId, DirectoryId directoryId, CancellationToken ct = default);
    Task<IEnumerable<DocumentOMAccess>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<IEnumerable<DocumentOMAccess>> GetByDirectoryIdAsync(DirectoryId directoryId, CancellationToken ct = default);
    Task<IEnumerable<DocumentOMAccess>> GetByUserAndDirectoriesAsync(int userId, IEnumerable<DirectoryId> directoryIds, CancellationToken ct = default);
    /// <summary>
    /// Performance: Gets OM access for multiple directories in a single query (prevents N+1).
    /// Returns a dictionary mapping DirectoryId to list of access records.
    /// </summary>
    Task<Dictionary<DirectoryId, IEnumerable<DocumentOMAccess>>> GetByDirectoryIdsAsync(IEnumerable<DirectoryId> directoryIds, CancellationToken ct = default);
    Task<IEnumerable<DocumentOMAccess>> GetPendingRequestsAsync(DirectoryId directoryId, CancellationToken ct = default);
    Task AddAsync(DocumentOMAccess access, CancellationToken ct = default);
    Task UpdateAsync(DocumentOMAccess access, CancellationToken ct = default);
    Task AddHistoryAsync(DocumentOMAccessHistory history, CancellationToken ct = default);
}
