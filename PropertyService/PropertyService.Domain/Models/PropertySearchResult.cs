using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Models;

/// <summary>
/// Result model for property search that includes related entities.
/// </summary>
public class PropertySearchResult
{
    public Property Property { get; set; } = null!;
    public PropertyAddress? Address { get; set; }
    public PropertyFinancialDetails? FinancialDetails { get; set; }
    public bool IsFavorite { get; set; }
    public int? DaysOnMarket { get; set; }
}
