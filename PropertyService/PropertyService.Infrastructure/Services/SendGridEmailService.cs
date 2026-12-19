using PropertyService.Domain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace PropertyService.Infrastructure.Services;

/// <summary>
/// SendGrid implementation of the email service.
/// </summary>
public class SendGridEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SendGridEmailService> _logger;

    public SendGridEmailService(
        IConfiguration configuration,
        ILogger<SendGridEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(
        string subject,
        List<EmailRecipient> recipients,
        string htmlContent,
        string? replyTo = null,
        string? fromName = null,
        CancellationToken ct = default)
    {
        var apiKey = _configuration["SendGrid:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogWarning("SendGrid API key is not configured");
            return false;
        }

        var fromEmail = _configuration["SendGrid:FromEmail"] ?? "noreply@datum.com";
        var defaultFromName = _configuration["SendGrid:FromName"] ?? "Datum";

        var client = new SendGridClient(apiKey);
        var from = new EmailAddress(fromEmail, fromName ?? defaultFromName);
        var msg = new SendGridMessage
        {
            From = from,
            Subject = subject,
            HtmlContent = htmlContent
        };

        foreach (var recipient in recipients.DistinctBy(r => r.Email))
        {
            msg.AddTo(new EmailAddress(recipient.Email, recipient.Name));
        }

        if (!string.IsNullOrWhiteSpace(replyTo))
        {
            msg.ReplyTo = new EmailAddress(replyTo);
        }

        try
        {
            var response = await client.SendEmailAsync(msg, ct);
            var statusCode = (int)response.StatusCode;

            if (statusCode >= 200 && statusCode < 300)
            {
                _logger.LogInformation(
                    "Email sent successfully: Subject={Subject}, Recipients={Recipients}, StatusCode={StatusCode}",
                    subject,
                    string.Join(", ", recipients.Select(r => r.Email)),
                    statusCode);
                return true;
            }

            var body = await response.Body.ReadAsStringAsync(ct);
            _logger.LogWarning(
                "Email send returned non-success status: Subject={Subject}, StatusCode={StatusCode}, Body={Body}",
                subject,
                statusCode,
                body);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to send email: Subject={Subject}, Recipients={Recipients}",
                subject,
                string.Join(", ", recipients.Select(r => r.Email)));
            return false;
        }
    }
}
