using Datum.Shared.Api;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting property highlights.
/// Returns the highlights configuration for a property.
/// </summary>
public class GetPropertyHighlightsQueryHandler : IRequestHandler<GetPropertyHighlightsQuery, Result<List<PropertyHighlightResponseModel>>>
{
    private readonly IPropertyHighlightsRepository _highlightsRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetPropertyHighlightsQueryHandler> _logger;

    public GetPropertyHighlightsQueryHandler(
        IPropertyHighlightsRepository highlightsRepository,
        IPropertyRepository propertyRepository,
        ILogger<GetPropertyHighlightsQueryHandler> logger)
    {
        _highlightsRepository = highlightsRepository;
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<List<PropertyHighlightResponseModel>>> Handle(GetPropertyHighlightsQuery request, CancellationToken ct)
    {
        // Optimize: Check property existence and get highlights in parallel to avoid N+1
        var propertyId = PropertyId.From(request.PropertyId);
        var propertyTask = _propertyRepository.GetByIdAsync(propertyId, ct);
        var highlightsTask = _highlightsRepository.GetByPropertyIdAsync(request.PropertyId, ct);
        
        await Task.WhenAll(propertyTask, highlightsTask);
        
        var property = await propertyTask;
        if (property == null)
        {
            _logger.LogWarning("Property not found for highlights: PropertyId={PropertyId}", request.PropertyId);
            return Result<List<PropertyHighlightResponseModel>>.NotFound("Property ID is invalid");
        }

        // Get highlights configuration (already loaded in parallel)
        var highlights = await highlightsTask;

        if (!highlights.Any())
        {
            _logger.LogInformation("No highlights found for property: PropertyId={PropertyId}", request.PropertyId);
            return Result<List<PropertyHighlightResponseModel>>.Success(new List<PropertyHighlightResponseModel>());
        }

        // Map to response model
        // Note: The actual field value formatting (like getCustomeGrid in PHP) would require
        // property financial details and other data. For now, we return the highlights configuration.
        // The frontend or a separate service can format the values based on property data.
        var response = highlights.Select(h => new PropertyHighlightResponseModel
        {
            Name = h.Icon,
            Icon = h.Icon, // Base64 icon would be generated here if needed
            Label = h.DisplayLabel,
            Field = h.Field,
            Class = h.Field
        }).ToList();

        return Result<List<PropertyHighlightResponseModel>>.Success(response);
    }
}

