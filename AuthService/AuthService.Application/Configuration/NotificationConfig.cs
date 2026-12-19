namespace AuthService.Application.Configuration;

public class NotificationConfig
{
    public const string SectionName = "Notifications";

    public TwilioConfig Twilio { get; set; } = new();
    public SendGridConfig SendGrid { get; set; } = new();
}

public class TwilioConfig
{
    public string? AccountSid { get; set; }
    public string? AuthToken { get; set; }
    public string? MessagingServiceSid { get; set; }
    public string? FromPhoneNumber { get; set; }
    public string? CountryCode { get; set; } // e.g. "+1"
}

public class SendGridConfig
{
    public string? ApiKey { get; set; }
    public string? FromEmail { get; set; }
    public string? FromName { get; set; }
}



