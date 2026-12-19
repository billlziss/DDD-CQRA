namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a team sub category/group (maps to TeamSubCategory table).
/// PropertyService-owned table.
/// </summary>
public class TeamSubCategory
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public int? ConfigurationId { get; private set; }
    public bool IsDeleted { get; private set; }

    protected TeamSubCategory() { }
}
