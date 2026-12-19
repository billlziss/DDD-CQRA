namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a tour request for a property.
/// Maps to TourRequests table.
/// </summary>
public class TourRequest
{
    public int Id { get; private set; }
    public int PropertyId { get; private set; }
    public int? UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public string? IpAddress { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime LastModifiedAt { get; private set; }

    protected TourRequest() { }

    public static TourRequest Create(
        int propertyId,
        int? userId,
        string name,
        string email,
        string subject,
        string message,
        string? ipAddress)
    {
        var now = DateTime.UtcNow;
        return new TourRequest
        {
            PropertyId = propertyId,
            UserId = userId,
            Name = name,
            Email = email.ToLowerInvariant().Trim(),
            Subject = subject,
            Message = message,
            IpAddress = ipAddress,
            CreatedDate = now,
            LastModifiedAt = now
        };
    }
}

