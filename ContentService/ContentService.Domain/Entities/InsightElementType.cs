namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a type of insight element.
/// </summary>
public class InsightElementType
{
    public int Id { get; private set; }
    public string? Name { get; private set; }

    protected InsightElementType() { }
}
