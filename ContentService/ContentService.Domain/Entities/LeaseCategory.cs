namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a lease category (maps to LeaseCategory table).
/// </summary>
public class LeaseCategory
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public bool Active { get; private set; }

    protected LeaseCategory() { }
}
