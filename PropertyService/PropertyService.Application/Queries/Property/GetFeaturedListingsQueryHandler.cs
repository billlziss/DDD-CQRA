using Datum.Shared.Api;
using Datum.Shared.Application;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting featured property listings.
/// </summary>
public class GetFeaturedListingsQueryHandler : IRequestHandler<GetFeaturedListingsQuery, Result<List<PropertyResponseModel>>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetFeaturedListingsQueryHandler> _logger;

    public GetFeaturedListingsQueryHandler(
        IPropertyRepository propertyRepository,
        ILogger<GetFeaturedListingsQueryHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<List<PropertyResponseModel>>> Handle(GetFeaturedListingsQuery request, CancellationToken ct)
    {
        try
        {
            var properties = await _propertyRepository.GetFeaturedListingsAsync(
                request.ConfigurationId,
                request.UserId,
                ct);

            var items = properties.Select(p => new PropertyResponseModel
            {
                Id = p.Id.Value,
                Name = p.Name,
                Title = p.Title,
                MetaDescription = p.MetaDescription,
                PropertyContent = p.PropertyContent,
                CDDescription = p.CDDescription,
                FeaturedImage = p.FeaturedImage,
                BannerImage = p.BannerImage,
                URLSlug = p.URLSlug,
                HashId = p.HashId,
                PropertyStatusId = p.PropertyStatusId,
                StatusDate = p.StatusDate,
                ConfigurationId = p.ConfigurationId,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            }).ToList();

            return Result<List<PropertyResponseModel>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting featured listings");
            return Result<List<PropertyResponseModel>>.Failure("Failed to get featured listings");
        }
    }
}

