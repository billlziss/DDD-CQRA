using Datum.Shared.Api;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Handler for recording a property page view.
/// Stores view tracking in OeplPropertyTracker table.
/// </summary>
public class RecordPageViewCommandHandler : IRequestHandler<RecordPageViewCommand, Result<bool>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IPropertyPageViewRepository _pageViewRepository;
    private readonly ILogger<RecordPageViewCommandHandler> _logger;

    public RecordPageViewCommandHandler(
        IPropertyRepository propertyRepository,
        IPropertyPageViewRepository pageViewRepository,
        ILogger<RecordPageViewCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _pageViewRepository = pageViewRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(RecordPageViewCommand request, CancellationToken ct)
    {
        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for page view: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property not found");
        }

        // Create page view tracking record
        var pageView = PropertyPageView.Create(
            request.PropertyId,
            request.UserId,
            request.UserIpAddress,
            request.DeviceType,
            request.ConfigurationId);

        await _pageViewRepository.AddAsync(pageView, ct);

        _logger.LogDebug("Property page view recorded: PropertyId={PropertyId}, UserId={UserId}, Device={DeviceType}",
            request.PropertyId, request.UserId, request.DeviceType);

        return Result<bool>.Success(true);
    }
}
