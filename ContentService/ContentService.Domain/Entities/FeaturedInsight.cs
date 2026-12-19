namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a featured insight for a configuration.
/// </summary>
public class FeaturedInsight
{
    public int Id { get; private set; }
    public int InsightId { get; private set; }
    public int ConfigurationId { get; private set; }
    public int? DisplayOrder { get; private set; }
    public DateTime? CreatedDate { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    // Navigation properties
    public virtual Insight? Insight { get; private set; }

    protected FeaturedInsight() { }

    public static FeaturedInsight Create(int insightId, int configurationId, int displayOrder)
    {
        return new FeaturedInsight
        {
            InsightId = insightId,
            ConfigurationId = configurationId,
            DisplayOrder = displayOrder,
            CreatedDate = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
    }
}
