namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents property listing settings including privacy level.
/// Maps to PropertyListingSetting table.
/// </summary>
public class PropertyListingSetting
{
    public int Id { get; private set; }
    public int PropertyId { get; private set; }
    public int? PrivacyLevelId { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    protected PropertyListingSetting() { }
}
