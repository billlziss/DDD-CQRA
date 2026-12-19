using Datum.Shared.Api;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to add press release history for a property.
/// datum_child_api: POST /v1/add-pressrelease
/// </summary>
public class AddPressReleaseHistoryCommand : IRequest<Result<AddPressReleaseHistoryResponse>>
{
    public int PropertyId { get; set; }
    public int? UserId { get; set; }
}

/// <summary>
/// Response model for AddPressReleaseHistoryCommand.
/// </summary>
public class AddPressReleaseHistoryResponse
{
    public bool IsPressReleaseFile { get; set; }
    public string? PressReleaseFile { get; set; }
    public string? PressReleaseLink { get; set; }
    public string? FileURL { get; set; }
}

/// <summary>
/// Validator for AddPressReleaseHistoryCommand.
/// </summary>
public class AddPressReleaseHistoryCommandValidator : AbstractValidator<AddPressReleaseHistoryCommand>
{
    public AddPressReleaseHistoryCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
    }
}

/// <summary>
/// Handler for adding press release history.
/// </summary>
public class AddPressReleaseHistoryCommandHandler : IRequestHandler<AddPressReleaseHistoryCommand, Result<AddPressReleaseHistoryResponse>>
{
    private readonly IPressReleaseService _pressReleaseService;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<AddPressReleaseHistoryCommandHandler> _logger;

    public AddPressReleaseHistoryCommandHandler(
        IPressReleaseService pressReleaseService,
        IPropertyRepository propertyRepository,
        ILogger<AddPressReleaseHistoryCommandHandler> logger)
    {
        _pressReleaseService = pressReleaseService;
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<AddPressReleaseHistoryResponse>> Handle(AddPressReleaseHistoryCommand request, CancellationToken ct)
    {
        try
        {
            // Get property press release info
            var pressReleaseInfo = await _pressReleaseService.GetPressReleaseInfoAsync(request.PropertyId, ct);

            if (pressReleaseInfo == null)
            {
                _logger.LogWarning("Press release not found for PropertyId={PropertyId}", request.PropertyId);
                return Result<AddPressReleaseHistoryResponse>.NotFound("Press release not found for this property");
            }

            // Get property to get URL slug
            var propertyId = PropertyId.From(request.PropertyId);
            var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

            if (property == null)
            {
                return Result<AddPressReleaseHistoryResponse>.NotFound("Property not found");
            }

            // Get configuration ID (default to 1 if not available)
            // TODO: Get from configuration repository if available
            var configurationId = 1;

            // Get user IP address (would need to be passed from controller)
            var userIp = "0.0.0.0"; // Default, should be passed from controller

            // Insert press release history
            var fileName = pressReleaseInfo.IsPressReleaseFile == 1 
                ? pressReleaseInfo.PressReleaseFile 
                : pressReleaseInfo.PressReleaseLink;

            await _pressReleaseService.AddPressReleaseHistoryAsync(
                request.PropertyId,
                request.UserId ?? 0,
                fileName ?? string.Empty,
                userIp,
                configurationId,
                ct);

            // Build file URL
            var pressReleaseBaseUrl = Environment.GetEnvironmentVariable("PROPERTY_PRESS_DOCUMENT_URL") ?? string.Empty;
            var fileUrl = pressReleaseInfo.IsPressReleaseFile == 1
                ? $"{pressReleaseBaseUrl}/{property.URLSlug}/{pressReleaseInfo.PressReleaseFile}"
                : pressReleaseInfo.PressReleaseLink;

            var response = new AddPressReleaseHistoryResponse
            {
                IsPressReleaseFile = pressReleaseInfo.IsPressReleaseFile == 1,
                PressReleaseFile = pressReleaseInfo.PressReleaseFile,
                PressReleaseLink = pressReleaseInfo.PressReleaseLink,
                FileURL = fileUrl
            };

            _logger.LogInformation(
                "Press release history added: PropertyId={PropertyId}, UserId={UserId}",
                request.PropertyId,
                request.UserId);

            return Result<AddPressReleaseHistoryResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding press release history: PropertyId={PropertyId}", request.PropertyId);
            return Result<AddPressReleaseHistoryResponse>.Failure("Failed to add press release history");
        }
    }
}

