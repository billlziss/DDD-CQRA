namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a content element within an insight.
/// </summary>
public class InsightElement
{
    public int Id { get; private set; }
    public int InsightId { get; private set; }
    public int InsightElementTypeId { get; private set; }
    public int? ElementOrder { get; private set; }
    public string? Content { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    // Navigation property
    public virtual Insight? Insight { get; private set; }
    public virtual InsightElementType? ElementType { get; private set; }

    protected InsightElement() { }
}
