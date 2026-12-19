namespace AuthService.Application.Services;

public interface INotificationSender
{
    Task SendEmailAsync(string toEmail, string? toName, string subject, string htmlBody, CancellationToken ct = default);
    Task SendSmsAsync(string toPhoneNumber, string message, CancellationToken ct = default);
}



