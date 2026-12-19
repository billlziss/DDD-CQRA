namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a newsletter subscription.
/// </summary>
public class Newsletter
{
    public int Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public int? UserId { get; private set; }
    public string? RequestIp { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime LastModifiedAt { get; private set; }

    protected Newsletter() { }

    public static Newsletter Create(
        string email,
        int? userId = null,
        string? requestIp = null)
    {
        var now = DateTime.UtcNow;
        return new Newsletter
        {
            Email = email.ToLowerInvariant().Trim(),
            UserId = userId,
            RequestIp = requestIp,
            CreatedDate = now,
            CreatedAt = now,
            UpdatedAt = now,
            LastModifiedAt = now
        };
    }
}

