using Datum.Shared.Api;
using PropertyService.Application.Models;
using PropertyService.Application.Queries.Property;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting a property preview.
/// Uses the same logic as GetPropertyQuery but can be extended for preview-specific data.
/// </summary>
public class GetPropertyPreviewQueryHandler : IRequestHandler<GetPropertyPreviewQuery, Result<PropertyResponseModel>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetPropertyPreviewQueryHandler> _logger;

    public GetPropertyPreviewQueryHandler(
        IPropertyRepository propertyRepository,
        ILogger<GetPropertyPreviewQueryHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<PropertyResponseModel>> Handle(GetPropertyPreviewQuery request, CancellationToken ct)
    {
        Domain.Entities.Property? property = null;

        if (request.PropertyId.HasValue)
        {
            var propertyId = PropertyId.From(request.PropertyId.Value);
            property = await _propertyRepository.GetByIdAsync(propertyId, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.HashId))
        {
            property = await _propertyRepository.GetByHashIdAsync(request.HashId, ct);
        }

        if (property == null)
        {
            _logger.LogWarning("Property not found for preview: PropertyId={PropertyId}, HashId={HashId}", 
                request.PropertyId, request.HashId);
            return Result<PropertyResponseModel>.NotFound("Property not found");
        }

        var response = new PropertyResponseModel
        {
            Id = property.Id.Value,
            Name = property.Name,
            Title = property.Title,
            MetaDescription = property.MetaDescription,
            PropertyContent = property.PropertyContent,
            CDDescription = property.CDDescription,
            FeaturedImage = property.FeaturedImage,
            BannerImage = property.BannerImage,
            URLSlug = property.URLSlug,
            HashId = property.HashId,
            PropertyStatusId = property.PropertyStatusId,
            StatusDate = property.StatusDate,
            ConfigurationId = property.ConfigurationId,
            CreatedAt = property.CreatedAt,
            UpdatedAt = property.UpdatedAt
        };

        return Result<PropertyResponseModel>.Success(response);
    }
}

