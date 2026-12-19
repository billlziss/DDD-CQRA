namespace ContentService.Domain.Entities;

public class LeaseListingType
{
    public int Id { get; private set; }
    public string? Description { get; private set; } // LeaseListingType table uses Description, not Name
    public bool Active { get; private set; }

    // Convenience property for consistent API
    public string? Name => Description;

    protected LeaseListingType() { }
}
