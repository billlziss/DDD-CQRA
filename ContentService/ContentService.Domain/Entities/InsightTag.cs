namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a tag associated with an insight.
/// </summary>
public class InsightTag
{
    public int Id { get; private set; }
    public int InsightId { get; private set; }
    public string? TagName { get; private set; }
    public bool IsSelected { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    // Navigation property
    public virtual Insight? Insight { get; private set; }

    protected InsightTag() { }
}
