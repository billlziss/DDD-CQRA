namespace UserDirectoryService.Infrastructure.Entities;

/// <summary>
/// Read-only EF Core entity mapping to the UserContactMapping table.
/// Maps only columns needed for agent directory queries.
/// </summary>
public class UserContactMappingReadModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? UserTypeId { get; set; }
    public int Status { get; set; }
    public int? ConfigurationId { get; set; }
}
