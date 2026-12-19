namespace StaticDataService.Domain.Entities;

/// <summary>
/// Represents a rate time period (maps to RateTimePeriod table).
/// </summary>
public class RateTimePeriod
{
    public int Id { get; private set; }
    public string? Description { get; private set; } // RateTimePeriod table uses Description, not Name
    public int SortOrder { get; private set; } // RateTimePeriod table uses SortOrder, not DisplayOrder
    public bool Active { get; private set; }

    // Convenience properties for consistent API
    public string? Name => Description;
    public int? DisplayOrder => SortOrder;

    protected RateTimePeriod() { }
}
