namespace UserDirectoryService.Infrastructure.Entities;

/// <summary>
/// Read-only EF Core entity mapping to the Users table.
/// Does NOT use IdentityUser — only maps columns needed for agent directory queries.
/// Key schema notes:
///   - "Username" column (lowercase 'n') maps to UserName property
///   - Table has trigger trg_Users_To_UserWatermark
/// </summary>
public class UserReadModel
{
    public int Id { get; set; }
    public string? UserName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Title { get; set; }
    public string? ProfileImage { get; set; }
    public string? Bio { get; set; }
    public string? LinkedIn { get; set; }
    public bool? IsWebsiteVisibility { get; set; }
    public int? DisplayOrder { get; set; }
    public int? AdminTypeId { get; set; }
    public int? EntityStatusId { get; set; }
    public int? ConfigurationId { get; set; }
    public bool? IsSuperAuthorizedAccount { get; set; }
}
