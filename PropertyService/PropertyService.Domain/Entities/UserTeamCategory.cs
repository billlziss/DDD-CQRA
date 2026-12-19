namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a user's team category assignment (maps to UserTeamCategories table).
/// PropertyService-owned table.
/// </summary>
public class UserTeamCategory
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int TeamCategoryId { get; private set; }

    // Navigation property
    public virtual TeamSubCategory? TeamSubCategory { get; private set; }

    protected UserTeamCategory() { }
}
