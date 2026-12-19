using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AuthService.Application.Configuration;
using AuthService.Application.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AuthService.Infrastructure.Services;

/// <summary>
/// Sends email (SendGrid) and SMS (Twilio) for legacy OTP and password flows.
/// </summary>
public class NotificationSender : INotificationSender
{
    private readonly HttpClient _httpClient;
    private readonly NotificationConfig _config;
    private readonly ILogger<NotificationSender> _logger;

    public NotificationSender(
        HttpClient httpClient,
        IOptions<NotificationConfig> config,
        ILogger<NotificationSender> logger)
    {
        _httpClient = httpClient;
        _config = config.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string? toName, string subject, string htmlBody, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_config.SendGrid.ApiKey))
        {
            _logger.LogWarning("SendGrid ApiKey not configured - skipping email to {Email}", toEmail);
            return;
        }

        var fromEmail = _config.SendGrid.FromEmail ?? "no-reply@datum.local";
        var fromName = _config.SendGrid.FromName ?? "Datum";

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.sendgrid.com/v3/mail/send");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _config.SendGrid.ApiKey);

        var payload = new
        {
            personalizations = new[]
            {
                new
                {
                    to = new[] { new { email = toEmail, name = toName } },
                    subject
                }
            },
            from = new { email = fromEmail, name = fromName },
            content = new[] { new { type = "text/html", value = htmlBody } }
        };

        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await _httpClient.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            _logger.LogWarning("SendGrid email failed: {Status} {Body}", (int)response.StatusCode, body);
        }
    }

    public async Task SendSmsAsync(string toPhoneNumber, string message, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_config.Twilio.AccountSid) || string.IsNullOrWhiteSpace(_config.Twilio.AuthToken))
        {
            _logger.LogWarning("Twilio AccountSid/AuthToken not configured - skipping SMS to {Phone}", toPhoneNumber);
            return;
        }

        // Normalize number: child_api uses COUNTRY_CODE + digits
        var normalized = toPhoneNumber.Trim();
        if (!normalized.StartsWith("+") && !string.IsNullOrWhiteSpace(_config.Twilio.CountryCode))
        {
            normalized = $"{_config.Twilio.CountryCode}{normalized}";
        }

        var url = $"https://api.twilio.com/2010-04-01/Accounts/{_config.Twilio.AccountSid}/Messages.json";

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        var authBytes = Encoding.ASCII.GetBytes($"{_config.Twilio.AccountSid}:{_config.Twilio.AuthToken}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));

        // Prefer MessagingServiceSid if provided; otherwise fallback to From number.
        var form = new List<KeyValuePair<string, string>>
        {
            new("To", normalized),
            new("Body", message)
        };

        if (!string.IsNullOrWhiteSpace(_config.Twilio.MessagingServiceSid))
        {
            form.Add(new("MessagingServiceSid", _config.Twilio.MessagingServiceSid));
        }
        else if (!string.IsNullOrWhiteSpace(_config.Twilio.FromPhoneNumber))
        {
            form.Add(new("From", _config.Twilio.FromPhoneNumber));
        }

        request.Content = new FormUrlEncodedContent(form);

        var response = await _httpClient.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            _logger.LogWarning("Twilio SMS failed: {Status} {Body}", (int)response.StatusCode, body);
        }
    }
}



