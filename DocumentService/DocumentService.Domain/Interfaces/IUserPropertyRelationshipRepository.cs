using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Interfaces;

/// <summary>
/// Repository interface for UserPropertyRelationship entities.
/// </summary>
public interface IUserPropertyRelationshipRepository
{
    Task<UserPropertyRelationship?> GetByIdAsync(UserPropertyRelationshipId id, CancellationToken ct = default);
    Task<UserPropertyRelationship?> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default);
    Task<IEnumerable<UserPropertyRelationship>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<IEnumerable<UserPropertyRelationship>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default);
    Task<IEnumerable<UserPropertyRelationship>> GetPendingDDRequestsAsync(int propertyId, CancellationToken ct = default);
    Task<bool> HasUserSignedNdaAsync(int userId, int propertyId, CancellationToken ct = default);
    Task<bool> HasUserDDAccessAsync(int userId, int propertyId, CancellationToken ct = default);
    Task AddAsync(UserPropertyRelationship relationship, CancellationToken ct = default);
    Task UpdateAsync(UserPropertyRelationship relationship, CancellationToken ct = default);
    Task<UserPropertyRelationship> GetOrCreateAsync(int userId, int propertyId, int? configurationId = null, CancellationToken ct = default);
}
