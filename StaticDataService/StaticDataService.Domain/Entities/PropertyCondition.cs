namespace StaticDataService.Domain.Entities;

/// <summary>
/// Represents a property condition (maps to PropertyConditions table).
/// </summary>
public class PropertyCondition
{
    public int Id { get; private set; }
    public string? Description { get; private set; } // PropertyConditions table uses Description, not Name
    public bool Active { get; private set; }

    // Convenience property for consistent API
    public string? Name => Description;

    protected PropertyCondition() { }
}
