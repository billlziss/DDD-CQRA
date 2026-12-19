namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents property highlights configuration.
/// </summary>
public class PropertyHighlights
{
    public int Id { get; private set; }
    public int PropertyId { get; private set; }
    public int EntityStatusId { get; private set; }
    public string Icon { get; private set; } = string.Empty;
    public string Field { get; private set; } = string.Empty;
    public string DisplayLabel { get; private set; } = string.Empty;
    public short SortingOrder { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    protected PropertyHighlights() { }
}

