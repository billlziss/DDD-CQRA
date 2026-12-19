namespace ContentService.Domain.Entities;

/// <summary>
/// Represents an acquisition criteria sub type (maps to AcquisitionCriteriaSubType table).
/// Used for cities within states, property sub-types, etc.
/// </summary>
public class AcquisitionCriteriaSubType
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public int? AcquisitionTypeId { get; private set; }
    public short Status { get; private set; } // AcquisitionCriteriaSubType table uses smallint (short), not int

    // Navigation property
    public AcquisitionCriteriaType? AcquisitionType { get; private set; }

    protected AcquisitionCriteriaSubType() { }
}
