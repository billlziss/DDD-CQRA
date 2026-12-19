using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Interfaces;

/// <summary>
/// Repository interface for Agreement (NDA) entities.
/// </summary>
public interface IAgreementRepository
{
    Task<Agreement?> GetByIdAsync(AgreementId id, CancellationToken ct = default);
    Task<Agreement?> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default);
    Task<Agreement?> GetByDocIdAsync(string docId, CancellationToken ct = default);
    Task<Agreement?> GetByDocIdAndUserIdAsync(string docId, int userId, CancellationToken ct = default);
    Task<IEnumerable<Agreement>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<IEnumerable<Agreement>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default);
    Task<bool> HasUserSignedAsync(int userId, int propertyId, CancellationToken ct = default);
    Task<IEnumerable<Agreement>> GetSignedAgreementsAsync(int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(Agreement agreement, CancellationToken ct = default);
}
