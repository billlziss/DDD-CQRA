using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Interfaces;

/// <summary>
/// Repository interface for DocumentDirectory entities.
/// </summary>
public interface IDirectoryRepository
{
    Task<DocumentDirectory?> GetByIdAsync(DirectoryId id, CancellationToken ct = default);
    Task<IEnumerable<DocumentDirectory>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default);
    Task<IEnumerable<DocumentDirectory>> GetByPropertyIdAndAccessLevelAsync(int propertyId, DocumentAccessLevel accessLevel, CancellationToken ct = default);
    Task<IEnumerable<DocumentDirectory>> GetChildrenAsync(DirectoryId parentId, CancellationToken ct = default);
    Task AddAsync(DocumentDirectory directory, CancellationToken ct = default);
    Task UpdateAsync(DocumentDirectory directory, CancellationToken ct = default);
    Task DeleteAsync(DocumentDirectory directory, CancellationToken ct = default);
}
