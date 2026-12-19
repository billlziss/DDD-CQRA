using Datum.Shared.Api;
using Datum.Shared.Application;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting a property by GUID.
/// </summary>
public class GetPropertyByGuidQueryHandler : IRequestHandler<GetPropertyByGuidQuery, Result<PropertyResponseModel>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetPropertyByGuidQueryHandler> _logger;

    public GetPropertyByGuidQueryHandler(
        IPropertyRepository propertyRepository,
        ILogger<GetPropertyByGuidQueryHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<PropertyResponseModel>> Handle(GetPropertyByGuidQuery request, CancellationToken ct)
    {
        try
        {
            var property = await _propertyRepository.GetByGuidAsync(request.Guid, ct);
            
            if (property == null)
            {
                return Result<PropertyResponseModel>.Failure("Property not found");
            }

            var model = new PropertyResponseModel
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

            return Result<PropertyResponseModel>.Success(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting property by GUID: {Guid}", request.Guid);
            return Result<PropertyResponseModel>.Failure("Failed to get property");
        }
    }
}

