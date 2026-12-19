using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for TourRequest entities.
/// </summary>
public interface ITourRequestRepository
{
    Task<TourRequest> AddAsync(TourRequest tourRequest, CancellationToken ct = default);
    Task<IEnumerable<TourRequest>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default);
    Task<IEnumerable<TourRequest>> GetByUserIdAsync(int userId, CancellationToken ct = default);
}

