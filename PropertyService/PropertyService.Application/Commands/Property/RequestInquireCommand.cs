using Datum.Shared.Api;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Services;
using PropertyService.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to submit a property inquiry request.
/// Sends a detailed inquiry email to all property agents with notifications enabled.
/// This is typically used for closed listing inquiries.
/// </summary>
public class RequestInquireCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WorkPhone { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Validator for RequestInquireCommand.
/// </summary>
public class RequestInquireCommandValidator : AbstractValidator<RequestInquireCommand>
{
    public RequestInquireCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("Property ID is required");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.WorkPhone).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
    }
}

/// <summary>
/// Handler for property inquiry requests.
/// </summary>
public class RequestInquireCommandHandler : IRequestHandler<RequestInquireCommand, Result<bool>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IPropertyAgentRepository _propertyAgentRepository;
    private readonly IUserInfoService _userInfoService;
    private readonly IEmailService _emailService;
    private readonly ILogger<RequestInquireCommandHandler> _logger;

    public RequestInquireCommandHandler(
        IPropertyRepository propertyRepository,
        IPropertyAgentRepository propertyAgentRepository,
        IUserInfoService userInfoService,
        IEmailService emailService,
        ILogger<RequestInquireCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _propertyAgentRepository = propertyAgentRepository;
        _userInfoService = userInfoService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(RequestInquireCommand request, CancellationToken ct)
    {
        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for inquiry: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property ID is invalid. Please try again");
        }

        // Get agents with notifications enabled
        var agentIds = (await _propertyAgentRepository.GetNotificationEnabledAgentIdsAsync(propertyId, ct)).ToList();

        if (!agentIds.Any())
        {
            _logger.LogWarning("No notification-enabled agents found for PropertyId={PropertyId}", request.PropertyId);
            // Still return success - inquiry was valid, just no one to notify
            return Result<bool>.Success(true);
        }

        // Get agent user details from AuthService
        var agentUsers = (await _userInfoService.GetUsersByIdsAsync(agentIds, ct)).ToList();

        if (!agentUsers.Any())
        {
            _logger.LogWarning("Could not fetch agent details from AuthService for PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.Success(true);
        }

        var recipients = agentUsers
            .Where(u => !string.IsNullOrWhiteSpace(u.Email))
            .Select(u => new EmailRecipient { Email = u.Email, Name = u.FullName })
            .ToList();

        if (!recipients.Any())
        {
            _logger.LogWarning("No valid agent emails found for PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.Success(true);
        }

        // Build email subject
        var subject = $"Closed Listing Inquiry | {property.Name}";
        var htmlContent = BuildInquiryEmailHtml(
            recipients,
            request.FirstName,
            request.LastName,
            request.Email,
            request.WorkPhone,
            request.Message,
            property.Name);

        var success = await _emailService.SendEmailAsync(
            subject,
            recipients,
            htmlContent,
            ct: ct);

        if (!success)
        {
            _logger.LogWarning("Failed to send inquiry email for PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.ExternalServiceError("Failed to send inquiry email");
        }

        _logger.LogInformation(
            "Inquiry request sent: PropertyId={PropertyId}, Inquirer={Email}, Recipients={Count}",
            request.PropertyId,
            request.Email,
            recipients.Count);

        return Result<bool>.Success(true);
    }

    private static string BuildInquiryEmailHtml(
        List<EmailRecipient> recipients,
        string firstName,
        string lastName,
        string email,
        string workPhone,
        string message,
        string propertyName)
    {
        // Determine greeting
        var greeting = recipients.Count == 1 && !string.IsNullOrWhiteSpace(recipients[0].Name)
            ? recipients[0].Name
            : "Agent";

        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ border-top: 3px solid #000F9F; padding-top: 20px; }}
        .content {{ padding: 20px 0; }}
        .info-box {{ background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0; }}
        .info-row {{ margin: 10px 0; }}
        .label {{ font-weight: bold; display: inline-block; width: 120px; }}
        .message-box {{ background-color: #fff; border-left: 4px solid #000F9F; padding: 15px; margin: 20px 0; }}
        .footer {{ color: #666; font-size: 12px; padding-top: 20px; border-top: 1px solid #eee; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h2>Closed Listing Inquiry</h2>
            <p>Dear {greeting},</p>
        </div>
        <div class=""content"">
            <p>You have received a new inquiry for <strong>{propertyName}</strong>.</p>
            
            <div class=""info-box"">
                <div class=""info-row"">
                    <span class=""label"">First Name:</span>
                    <span>{firstName}</span>
                </div>
                <div class=""info-row"">
                    <span class=""label"">Last Name:</span>
                    <span>{lastName}</span>
                </div>
                <div class=""info-row"">
                    <span class=""label"">Phone:</span>
                    <span>{workPhone}</span>
                </div>
                <div class=""info-row"">
                    <span class=""label"">Email:</span>
                    <span>{email}</span>
                </div>
                <div class=""info-row"">
                    <span class=""label"">Subject:</span>
                    <span>Closed Listing Inquiry | {propertyName}</span>
                </div>
            </div>

            <div class=""message-box"">
                <strong>Message:</strong>
                <p>{message}</p>
            </div>
        </div>
        <div class=""footer"">
            <p>This is an automated notification from the property management system.</p>
        </div>
    </div>
</body>
</html>";
    }
}

