using Datum.Shared.Api;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting a property by ID, hash ID, or URL slug.
/// </summary>
public class GetPropertyQueryHandler : IRequestHandler<GetPropertyQuery, Result<PropertyResponseModel>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetPropertyQueryHandler> _logger;

    public GetPropertyQueryHandler(
        IPropertyRepository propertyRepository,
        ILogger<GetPropertyQueryHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<PropertyResponseModel>> Handle(GetPropertyQuery request, CancellationToken ct)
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
        else if (!string.IsNullOrWhiteSpace(request.UrlSlug))
        {
            property = await _propertyRepository.GetByUrlSlugAsync(request.UrlSlug, ct);
        }

        if (property == null)
        {
            _logger.LogWarning("Property not found: PropertyId={PropertyId}, HashId={HashId}, UrlSlug={UrlSlug}", 
                request.PropertyId, request.HashId, request.UrlSlug);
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

