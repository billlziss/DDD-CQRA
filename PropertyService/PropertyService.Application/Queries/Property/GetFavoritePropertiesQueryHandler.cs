using Datum.Shared.Api;
using Datum.Shared.Application;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting user's favorite properties.
/// </summary>
public class GetFavoritePropertiesQueryHandler : IRequestHandler<GetFavoritePropertiesQuery, Result<PagedResult<PropertyResponseModel>>>
{
    private readonly IFavoritePropertyRepository _favoriteRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetFavoritePropertiesQueryHandler> _logger;

    public GetFavoritePropertiesQueryHandler(
        IFavoritePropertyRepository favoriteRepository,
        IPropertyRepository propertyRepository,
        ILogger<GetFavoritePropertiesQueryHandler> logger)
    {
        _favoriteRepository = favoriteRepository;
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<PagedResult<PropertyResponseModel>>> Handle(GetFavoritePropertiesQuery request, CancellationToken ct)
    {
        // Get favorite property IDs for the user
        var favoritePropertyIds = await _favoriteRepository.GetFavoritePropertyIdsAsync(
            request.UserId, request.ConfigurationId, ct);

        var favoriteIdsList = favoritePropertyIds.ToList();

        if (!favoriteIdsList.Any())
        {
            return Result<PagedResult<PropertyResponseModel>>.Success(
                new PagedResult<PropertyResponseModel>(
                    new List<PropertyResponseModel>(),
                    0,
                    request.PageNumber,
                    request.PageSize));
        }

        // Paginate the property IDs
        var totalCount = favoriteIdsList.Count;
        var pagedPropertyIds = favoriteIdsList
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        // Performance: Fetch all properties in a single batch query (prevents N+1)
        var properties = await _propertyRepository.GetByIdsAsync(pagedPropertyIds, ct);
        var propertiesDict = properties.ToDictionary(p => p.Id.Value, p => p);

        // Map to response models
        var items = pagedPropertyIds
            .Where(id => propertiesDict.ContainsKey(id))
            .Select(id =>
            {
                var property = propertiesDict[id];
                return new PropertyResponseModel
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
                    UpdatedAt = property.UpdatedAt,
                    IsFavorite = true
                };
            })
            .ToList();

        var pagedResult = new PagedResult<PropertyResponseModel>(
            items,
            totalCount,
            request.PageNumber,
            request.PageSize);

        _logger.LogInformation("Retrieved {Count} favorite properties for user {UserId}",
            items.Count, request.UserId);

        return Result<PagedResult<PropertyResponseModel>>.Success(pagedResult);
    }
}

