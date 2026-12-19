namespace ContentService.Domain.Entities;

/// <summary>
/// Represents an industry role lookup value (maps to IndustryRoles table).
/// </summary>
public class IndustryRole
{
    public int Id { get; private set; }
    public string? Role { get; private set; }
    public short? DisplayOrder { get; private set; } // Matches datum_api: short (Int16)
    public bool Active { get; private set; }

    protected IndustryRole() { }
}
