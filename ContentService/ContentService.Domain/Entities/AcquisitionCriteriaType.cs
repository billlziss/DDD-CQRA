namespace ContentService.Domain.Entities;

/// <summary>
/// Represents an acquisition criteria type (maps to AcquisitionCriteriaType table).
/// Used for property types, locations (states), lease types, etc.
/// ModuleId determines the category:
/// - 2 = Contact states
/// - 6 = Lease types
/// - 11 = Regions
/// - 14 = Space sub types
/// </summary>
public class AcquisitionCriteriaType
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public int? ModuleId { get; private set; }
    public int? RegionId { get; private set; }
    public short Status { get; private set; } // AcquisitionCriteriaType table uses smallint (short), not int

    // Navigation property
    public ICollection<AcquisitionCriteriaSubType> SubTypes { get; private set; } = new List<AcquisitionCriteriaSubType>();

    protected AcquisitionCriteriaType() { }
}
