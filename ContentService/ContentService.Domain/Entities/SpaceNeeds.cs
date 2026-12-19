namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a space needs lookup value (maps to SpaceNeeds table).
/// </summary>
public class SpaceNeeds
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public int? Order { get; private set; }
    public bool Active { get; private set; }

    protected SpaceNeeds() { }
}
