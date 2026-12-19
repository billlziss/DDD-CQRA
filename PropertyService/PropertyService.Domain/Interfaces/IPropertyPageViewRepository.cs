using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for PropertyPageView entity.
/// </summary>
public interface IPropertyPageViewRepository
{
    /// <summary>
    /// Adds a new page view record.
    /// </summary>
    Task AddAsync(PropertyPageView pageView, CancellationToken ct = default);

    /// <summary>
    /// Gets page view count for a property.
    /// </summary>
    Task<int> GetViewCountByPropertyIdAsync(int propertyId, CancellationToken ct = default);

    /// <summary>
    /// Gets page views for a property within a date range.
    /// </summary>
    Task<IEnumerable<PropertyPageView>> GetByPropertyIdAsync(
        int propertyId,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken ct = default);
}
