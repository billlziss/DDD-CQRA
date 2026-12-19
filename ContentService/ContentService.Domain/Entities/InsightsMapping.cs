using System.ComponentModel.DataAnnotations.Schema;

namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a mapping between insights and configurations.
/// Used for multi-tenant insight sharing.
/// </summary>
public class InsightsMapping
{
    public int Id { get; private set; }
    public int InsightId { get; private set; }
    public int ConfigurationId { get; private set; }
    
    [NotMapped] // Column doesn't exist in database
    public int? StageStatusId { get; private set; }
    public int? SaveStatusId { get; private set; }
    public bool? IsFeatured { get; private set; }
    public int? DisplayOrder { get; private set; }
    public bool? ModifiedByHost { get; private set; }
    public int? CreatedBy { get; private set; }
    public DateTime? CreatedDate { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime? UpdatedDate { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    // Navigation properties
    public virtual Insight? Insight { get; private set; }

    protected InsightsMapping() { }
}
