namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a property listing status (maps to PropertyStatus/ListingStatus table).
/// </summary>
public class ListingStatus
{
    public int Id { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } // PropertyStatus table uses IsActive, not Active

    // Convenience property for consistent API
    public string? Name => Description;

    protected ListingStatus() { }
}
