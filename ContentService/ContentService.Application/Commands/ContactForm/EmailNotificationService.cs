using Microsoft.Extensions.Logging;

namespace ContentService.Application.Commands.ContactForm;

/// <summary>
/// Service for sending email notifications asynchronously.
/// Performance: Email sending is non-blocking and handled in the background.
/// </summary>
public interface IEmailNotificationService
{
    /// <summary>
    /// Sends an email notification asynchronously without blocking the request thread.
    /// </summary>
    Task SendContactFormNotificationAsync(
        string firstName,
        string lastName,
        string email,
        string? subject,
        string? message,
        string? filePath,
        CancellationToken ct = default);

    /// <summary>
    /// Sends insight sharing email to multiple recipients.
    /// </summary>
    Task SendInsightSharingEmailAsync(
        string insightTitle,
        string insightUrl,
        List<string> recipientEmails,
        string senderName,
        string senderEmail,
        string subject,
        string? message,
        int? configurationId,
        CancellationToken ct = default);
}

/// <summary>
/// Implementation of email notification service.
/// Note: This should be integrated with your email service (SendGrid, Azure Communication Services, etc.)
/// </summary>
public class EmailNotificationService : IEmailNotificationService
{
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(ILogger<EmailNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task SendContactFormNotificationAsync(
        string firstName,
        string lastName,
        string email,
        string? subject,
        string? message,
        string? filePath,
        CancellationToken ct = default)
    {
        // Performance: Fire and forget - don't block the request thread
        // In production, this should use a message queue (Azure Service Bus, RabbitMQ, etc.)
        // or a background job service (Hangfire, Quartz, etc.)
        
        _ = Task.Run(async () =>
        {
            try
            {
                // TODO: Integrate with your email service
                // Example: await _sendGridService.SendEmailAsync(...);
                // Example: await _azureCommunicationService.SendEmailAsync(...);
                
                _logger.LogInformation(
                    "Contact form email notification sent (async): {Email}, Subject: {Subject}",
                    email.Substring(0, Math.Min(50, email.Length)),
                    subject);
            }
            catch (Exception ex)
            {
                // Log error but don't fail the request
                _logger.LogError(ex,
                    "Failed to send contact form email notification: {Email}",
                    email.Substring(0, Math.Min(50, email.Length)));
            }
        }, ct);

        // Return immediately without waiting for email to send
        await Task.CompletedTask;
    }

    public async Task SendInsightSharingEmailAsync(
        string insightTitle,
        string insightUrl,
        List<string> recipientEmails,
        string senderName,
        string senderEmail,
        string subject,
        string? message,
        int? configurationId,
        CancellationToken ct = default)
    {
        // Performance: Fire and forget - don't block the request thread
        _ = Task.Run(async () =>
        {
            try
            {
                // TODO: Integrate with your email service (SendGrid, Azure Communication Services, etc.)
                // Build email HTML body
                var emailBody = BuildInsightSharingEmailBody(insightTitle, insightUrl, senderName, message);
                
                // Example: await _sendGridService.SendBulkEmailAsync(recipientEmails, subject, emailBody, senderEmail, senderName);
                // Example: await _azureCommunicationService.SendEmailAsync(...);
                
                _logger.LogInformation(
                    "Insight sharing email sent (async): InsightTitle={Title}, RecipientCount={Count}, Sender={Sender}",
                    insightTitle.Substring(0, Math.Min(50, insightTitle.Length)),
                    recipientEmails.Count,
                    senderEmail.Substring(0, Math.Min(50, senderEmail.Length)));
            }
            catch (Exception ex)
            {
                // Log error but don't fail the request
                _logger.LogError(ex,
                    "Failed to send insight sharing email: InsightTitle={Title}, Sender={Sender}",
                    insightTitle.Substring(0, Math.Min(50, insightTitle.Length)),
                    senderEmail.Substring(0, Math.Min(50, senderEmail.Length)));
            }
        }, ct);

        // Return immediately without waiting for email to send
        await Task.CompletedTask;
    }

    private static string BuildInsightSharingEmailBody(string insightTitle, string insightUrl, string senderName, string? message)
    {
        var body = new System.Text.StringBuilder();
        body.AppendLine($"<p>Hello,</p>");
        body.AppendLine($"<p>{senderName} has shared an insight with you:</p>");
        body.AppendLine($"<h3>{insightTitle}</h3>");
        
        if (!string.IsNullOrWhiteSpace(message))
        {
            body.AppendLine($"<p>{message}</p>");
        }
        
        if (!string.IsNullOrWhiteSpace(insightUrl))
        {
            body.AppendLine($"<p><a href=\"{insightUrl}\" style=\"background-color: #007bff; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; display: inline-block;\">View Insight</a></p>");
        }
        
        body.AppendLine($"<p>Best regards,<br/>Datum Team</p>");
        
        return body.ToString();
    }
}

