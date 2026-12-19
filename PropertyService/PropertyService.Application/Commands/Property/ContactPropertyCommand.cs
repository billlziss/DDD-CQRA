using Datum.Shared.Api;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Services;
using PropertyService.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to contact property owner/agent.
/// Sends an inquiry email to all property agents with notifications enabled.
/// </summary>
public class ContactPropertyCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? UserId { get; set; }
}

/// <summary>
/// Validator for ContactPropertyCommand.
/// </summary>
public class ContactPropertyCommandValidator : AbstractValidator<ContactPropertyCommand>
{
    public ContactPropertyCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Message).NotEmpty();
    }
}

/// <summary>
/// Handler for contacting property agents.
/// </summary>
public class ContactPropertyCommandHandler : IRequestHandler<ContactPropertyCommand, Result<bool>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IPropertyAgentRepository _propertyAgentRepository;
    private readonly IUserInfoService _userInfoService;
    private readonly IEmailService _emailService;
    private readonly ILogger<ContactPropertyCommandHandler> _logger;

    public ContactPropertyCommandHandler(
        IPropertyRepository propertyRepository,
        IPropertyAgentRepository propertyAgentRepository,
        IUserInfoService userInfoService,
        IEmailService emailService,
        ILogger<ContactPropertyCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _propertyAgentRepository = propertyAgentRepository;
        _userInfoService = userInfoService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(ContactPropertyCommand request, CancellationToken ct)
    {
        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for contact: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property not found");
        }

        // Get agents with notifications enabled
        var agentIds = (await _propertyAgentRepository.GetNotificationEnabledAgentIdsAsync(propertyId, ct)).ToList();

        if (!agentIds.Any())
        {
            _logger.LogWarning("No notification-enabled agents found for PropertyId={PropertyId}", request.PropertyId);
            // Still return success - no agents to notify is not an error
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

        var subject = $"New Contact Inquiry: {property.Name}";
        var htmlContent = BuildContactEmailHtml(property.Name, request.Message, recipients);

        var success = await _emailService.SendEmailAsync(
            subject,
            recipients,
            htmlContent,
            ct: ct);

        if (!success)
        {
            _logger.LogWarning("Failed to send contact email for PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.ExternalServiceError("Failed to send email");
        }

        _logger.LogInformation(
            "Contact inquiry sent: PropertyId={PropertyId}, Recipients={Count}",
            request.PropertyId,
            recipients.Count);

        return Result<bool>.Success(true);
    }

    private static string BuildContactEmailHtml(string propertyName, string message, List<EmailRecipient> recipients)
    {
        // Determine greeting
        var greeting = recipients.Count == 1 && !string.IsNullOrWhiteSpace(recipients[0].Name)
            ? recipients[0].Name
            : "Team";

        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ border-top: 3px solid #000F9F; padding-top: 20px; }}
        .content {{ padding: 20px 0; }}
        .message-box {{ background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0; }}
        .footer {{ color: #666; font-size: 12px; padding-top: 20px; border-top: 1px solid #eee; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h2>New Contact Inquiry</h2>
            <p>Dear {greeting},</p>
        </div>
        <div class=""content"">
            <p>You have received a new contact inquiry for <strong>{propertyName}</strong>.</p>
            <div class=""message-box"">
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
