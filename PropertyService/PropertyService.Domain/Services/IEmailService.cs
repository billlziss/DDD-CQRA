namespace PropertyService.Domain.Services;

/// <summary>
/// Email service interface for sending emails.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an email to one or more recipients.
    /// </summary>
    Task<bool> SendEmailAsync(
        string subject,
        List<EmailRecipient> recipients,
        string htmlContent,
        string? replyTo = null,
        string? fromName = null,
        CancellationToken ct = default);
}

/// <summary>
/// Represents an email recipient.
/// </summary>
public class EmailRecipient
{
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
}
