namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a user's license (maps to UserLicense table).
/// PropertyService-owned table.
/// </summary>
public class UserLicense
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string? State { get; private set; }
    public string? Text { get; private set; }

    protected UserLicense() { }
}
