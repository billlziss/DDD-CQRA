namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a building class lookup value (maps to BuildingClass table).
/// </summary>
public class BuildingClass
{
    public int Id { get; private set; }
    public string? Description { get; private set; }
    public bool Active { get; private set; }

    // Convenience property for consistent API
    public string? Name => Description;

    protected BuildingClass() { }
}
