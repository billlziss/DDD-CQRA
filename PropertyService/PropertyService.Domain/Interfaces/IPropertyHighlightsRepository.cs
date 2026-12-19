using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for PropertyHighlights entities.
/// </summary>
public interface IPropertyHighlightsRepository
{
    Task<IEnumerable<PropertyHighlights>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default);
}

