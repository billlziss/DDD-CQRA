using ContentService.Application.Commands.ContactForm;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Commands.Insights;

/// <summary>
/// Command to share an insight/article via email.
/// datum_child_api: POST /v1/insights-sharing-email
/// </summary>
public class ShareInsightEmailCommand : IRequest<Result<ShareInsightEmailResponse>>
{
    public int InsightId { get; set; }
    public string ShareEmail { get; set; } = string.Empty; // Comma-separated emails
    public string YourEmail { get; set; } = string.Empty;
    public string YourName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? InsightUrl { get; set; }
    public int? ConfigurationId { get; set; }
}

public class ShareInsightEmailResponse
{
    public string Message { get; set; } = "Email sent successfully.";
}

public class ShareInsightEmailCommandHandler : IRequestHandler<ShareInsightEmailCommand, Result<ShareInsightEmailResponse>>
{
    private readonly IInsightRepository _insightRepository;
    private readonly IEmailNotificationService _emailService;
    private readonly ILogger<ShareInsightEmailCommandHandler> _logger;

    public ShareInsightEmailCommandHandler(
        IInsightRepository insightRepository,
        IEmailNotificationService emailService,
        ILogger<ShareInsightEmailCommandHandler> logger)
    {
        _insightRepository = insightRepository;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<ShareInsightEmailResponse>> Handle(ShareInsightEmailCommand request, CancellationToken ct)
    {
        try
        {
            // Get insight details
            var insight = await _insightRepository.GetByIdAsync(request.InsightId, ct);
            if (insight == null)
            {
                _logger.LogWarning("Insight not found for sharing: InsightId={InsightId}", request.InsightId);
                return Result<ShareInsightEmailResponse>.NotFound("Insight not found");
            }

            // Parse email addresses (handle comma-separated, newline-separated, or slash-separated)
            var emailAddresses = ParseEmailAddresses(request.ShareEmail);

            if (!emailAddresses.Any())
            {
                return Result<ShareInsightEmailResponse>.Failure("At least one recipient email address is required");
            }

            // Build email subject
            var insightTitle = insight.PostTitle ?? "Insight";
            var subject = string.IsNullOrWhiteSpace(request.Subject) 
                ? $"{insightTitle} Shared by {request.YourName}"
                : request.Subject;

            // Get insight URL (use provided URL or construct from insight data)
            var insightUrl = request.InsightUrl ?? string.Empty;

            // Send email asynchronously
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendInsightSharingEmailAsync(
                        insight.PostTitle ?? "Insight",
                        insightUrl,
                        emailAddresses,
                        request.YourName,
                        request.YourEmail,
                        subject,
                        request.Message,
                        request.ConfigurationId,
                        ct);

                    _logger.LogInformation("Insight sharing email sent successfully: InsightId={InsightId}, RecipientCount={Count}",
                        request.InsightId, emailAddresses.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send insight sharing email: InsightId={InsightId}",
                        request.InsightId);
                }
            }, ct);

            _logger.LogInformation("Insight sharing email request processed: InsightId={InsightId}, RecipientCount={Count}",
                request.InsightId, emailAddresses.Count);

            return Result<ShareInsightEmailResponse>.Success(new ShareInsightEmailResponse
            {
                Message = "Email sent successfully."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sharing insight via email: InsightId={InsightId}",
                request.InsightId);
            return Result<ShareInsightEmailResponse>.Failure(
                "An error occurred while sending the email. Please try again later.");
        }
    }

    private static List<string> ParseEmailAddresses(string emailString)
    {
        if (string.IsNullOrWhiteSpace(emailString))
            return new List<string>();

        // Replace newlines and slashes with commas
        var normalized = emailString
            .Replace("\r\n", ",")
            .Replace("\n", ",")
            .Replace("/", ",");

        // Split by comma and clean up
        return normalized
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(e => e.Trim())
            .Where(e => !string.IsNullOrWhiteSpace(e) && e.Contains('@'))
            .Distinct()
            .ToList();
    }
}

