using Datum.Shared.Api;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Services;
using PropertyService.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to share a property tour request with agents.
/// datum_child_api: POST /v1/tour-sharing
/// </summary>
public class TourSharingPropertyCommand : IRequest<Result<TourSharingPropertyResponse>>
{
    public int PropertyId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? YourName { get; set; }
    public string? YourEmail { get; set; }
    public int? UserId { get; set; }
    public string? UserIpAddress { get; set; }
    public int? ConfigurationId { get; set; }
}

public class TourSharingPropertyResponse
{
    public string Message { get; set; } = "Tour request sent successfully";
}

public class TourSharingPropertyCommandValidator : AbstractValidator<TourSharingPropertyCommand>
{
    public TourSharingPropertyCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.Message).NotEmpty().WithMessage("Message is required");
    }
}

public class TourSharingPropertyCommandHandler : IRequestHandler<TourSharingPropertyCommand, Result<TourSharingPropertyResponse>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IPropertyAgentRepository _propertyAgentRepository;
    private readonly IAgentRepository _agentRepository;
    private readonly ITourRequestRepository _tourRequestRepository;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TourSharingPropertyCommandHandler> _logger;

    public TourSharingPropertyCommandHandler(
        IPropertyRepository propertyRepository,
        IPropertyAgentRepository propertyAgentRepository,
        IAgentRepository agentRepository,
        ITourRequestRepository tourRequestRepository,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<TourSharingPropertyCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _propertyAgentRepository = propertyAgentRepository;
        _agentRepository = agentRepository;
        _tourRequestRepository = tourRequestRepository;
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<TourSharingPropertyResponse>> Handle(TourSharingPropertyCommand request, CancellationToken ct)
    {
        try
        {
            // Get property
            var property = await _propertyRepository.GetByIdAsync(PropertyId.From(request.PropertyId), ct);
            if (property == null)
            {
                _logger.LogWarning("Property not found for tour request: PropertyId={PropertyId}", request.PropertyId);
                return Result<TourSharingPropertyResponse>.NotFound("Property not found");
            }

            // Get property agents (primary agents - not additional)
            var propertyId = PropertyId.From(request.PropertyId);
            var allPropertyAgents = await _propertyAgentRepository.GetByPropertyIdAsync(propertyId, ct);
            
            var primaryAgents = allPropertyAgents
                .Where(pa => !pa.IsAdditionalAgent && pa.EntityStatusId == 1)
                .ToList();

            // Get additional agents with notifications enabled
            var additionalAgents = allPropertyAgents
                .Where(pa => pa.IsAdditionalAgent && pa.EntityStatusId == 1 && pa.IsNotificationEnabled)
                .ToList();

            if (!primaryAgents.Any())
            {
                _logger.LogWarning("No agents found for property tour request: PropertyId={PropertyId}", request.PropertyId);
                return Result<TourSharingPropertyResponse>.Failure("No agents found for this property");
            }

            // Get agent details (FirstName, LastName, Email) by agent IDs
            var primaryAgentIds = primaryAgents.Select(pa => pa.AgentId).ToList();
            var additionalAgentIds = additionalAgents.Select(pa => pa.AgentId).ToList();
            
            var allAgentIds = primaryAgentIds.Union(additionalAgentIds).Distinct().ToList();
            
            // Fetch agents in parallel for better performance
            var agentTasks = allAgentIds.Select(id => _agentRepository.GetByIdAsync(id, ct));
            var agentResults = await Task.WhenAll(agentTasks);
            var agents = agentResults.Where(a => a != null).ToList()!;
            var agentsDict = agents.ToDictionary(a => a.Id, a => a);

            // Build agent email lists
            var agentTo = primaryAgents
                .Where(pa => agentsDict.ContainsKey(pa.AgentId))
                .Select(pa =>
                {
                    var agent = agentsDict[pa.AgentId];
                    return new EmailRecipient
                    {
                        Email = agent.Email ?? string.Empty,
                        Name = $"{agent.FirstName} {agent.LastName}".Trim()
                    };
                })
                .Where(a => !string.IsNullOrWhiteSpace(a.Email))
                .ToList();

            var agentAdditional = additionalAgents
                .Where(pa => agentsDict.ContainsKey(pa.AgentId))
                .Select(pa =>
                {
                    var agent = agentsDict[pa.AgentId];
                    return new EmailRecipient
                    {
                        Email = agent.Email ?? string.Empty,
                        Name = $"{agent.FirstName} {agent.LastName}".Trim()
                    };
                })
                .Where(a => !string.IsNullOrWhiteSpace(a.Email))
                .ToList();

            // Determine sender information
            var senderName = request.YourName ?? "Guest";
            var senderEmail = request.YourEmail ?? string.Empty;

            // Build contact link (dashboard URL)
            var dashboardUrl = _configuration["Dashboard:Url"] ?? Environment.GetEnvironmentVariable("DASHBOARD_URL") ?? "#";
            var contactLink = $"{dashboardUrl.TrimEnd('/')}/listing/{request.PropertyId}";

            // Build email content
            var subject = $"New Tour Request: {property.Name}";
            var greeting = agentTo.Count == 1 ? agentTo[0].Name : "Team";
            var htmlContent = BuildTourRequestEmailHtml(
                property.Name,
                greeting,
                senderName,
                senderEmail,
                request.Message,
                contactLink);

            // Send email to agents
            var emailSuccess = await _emailService.SendEmailAsync(
                subject,
                agentTo,
                htmlContent,
                replyTo: senderEmail,
                fromName: senderName,
                ct: ct);

            // Send to additional agents if any
            if (agentAdditional.Any() && emailSuccess)
            {
                await _emailService.SendEmailAsync(
                    subject,
                    agentAdditional,
                    htmlContent,
                    replyTo: senderEmail,
                    fromName: senderName,
                    ct: ct);
            }

            // Save tour request
            var tourRequest = TourRequest.Create(
                request.PropertyId,
                request.UserId,
                senderName,
                senderEmail,
                subject,
                request.Message,
                request.UserIpAddress);

            await _tourRequestRepository.AddAsync(tourRequest, ct);

            _logger.LogInformation(
                "Tour request sent successfully: PropertyId={PropertyId}, UserId={UserId}, AgentCount={Count}",
                request.PropertyId,
                request.UserId,
                agentTo.Count + agentAdditional.Count);

            return Result<TourSharingPropertyResponse>.Success(new TourSharingPropertyResponse
            {
                Message = "Tour request sent successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending tour request: PropertyId={PropertyId}", request.PropertyId);
            return Result<TourSharingPropertyResponse>.Failure(
                "An error occurred while sending the tour request. Please try again later.");
        }
    }

    private static string BuildTourRequestEmailHtml(
        string propertyName,
        string greeting,
        string senderName,
        string senderEmail,
        string message,
        string contactLink)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ border-top: 3px solid #000F9F; padding-top: 20px; }}
        .content {{ padding: 20px 0; }}
        .footer {{ color: #666; font-size: 12px; padding-top: 20px; border-top: 1px solid #eee; }}
        .button {{ background-color: #000F9F; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; display: inline-block; margin-top: 10px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h2>New Tour Request</h2>
            <p>Hello {greeting},</p>
        </div>
        <div class=""content"">
            <p><strong>{senderName}</strong> has requested a tour for the following property:</p>
            <h3>{propertyName}</h3>
            <p><strong>Contact Information:</strong></p>
            <ul>
                <li>Name: {senderName}</li>
                <li>Email: {senderEmail}</li>
            </ul>
            <p><strong>Message:</strong></p>
            <p>{message}</p>
            <p><a href=""{contactLink}"" class=""button"">View Property Details</a></p>
        </div>
        <div class=""footer"">
            <p>This is an automated message from Duxre. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
    }
}

