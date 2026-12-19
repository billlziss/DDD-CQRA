namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a contact form submission.
/// </summary>
public class ContactFormSubmission
{
    public int Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string? Subject { get; private set; }
    public string? Message { get; private set; }
    public string? FilePath { get; private set; }
    public string? FileName { get; private set; }
    public string? FileMimeType { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public int? ConfigurationId { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime LastModifiedAt { get; private set; }

    protected ContactFormSubmission() { }

    public static ContactFormSubmission Create(
        string firstName,
        string lastName,
        string email,
        string? phone = null,
        string? subject = null,
        string? message = null,
        string? filePath = null,
        string? fileName = null,
        string? fileMimeType = null,
        string? ipAddress = null,
        string? userAgent = null,
        int? configurationId = null)
    {
        var now = DateTime.UtcNow;
        return new ContactFormSubmission
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email.ToLowerInvariant().Trim(),
            Phone = phone,
            Subject = subject,
            Message = message,
            FilePath = filePath,
            FileName = fileName,
            FileMimeType = fileMimeType,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            ConfigurationId = configurationId,
            CreatedDate = now,
            LastModifiedAt = now
        };
    }
}

