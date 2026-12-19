using Datum.Shared.Api;
using Datum.Shared.Application;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for searching properties with filtering and pagination.
/// Uses AdvancedSearchAsync for full filtering support including location, financials, etc.
/// </summary>
public class SearchPropertiesQueryHandler : IRequestHandler<SearchPropertiesQuery, Result<PagedResult<PropertyResponseModel>>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<SearchPropertiesQueryHandler> _logger;

    public SearchPropertiesQueryHandler(
        IPropertyRepository propertyRepository,
        ILogger<SearchPropertiesQueryHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<PagedResult<PropertyResponseModel>>> Handle(SearchPropertiesQuery request, CancellationToken ct)
    {
        var filter = new PropertySearchFilter
        {
            // Basic filters
            ConfigurationId = request.ConfigurationId,
            PropertyStatusId = request.PropertyStatusId,
            EntityStatusId = request.EntityStatusId,
            IsFeatured = request.IsFeatured,

            // Location filters
            States = request.States,
            Cities = request.Cities,
            ZipCode = request.ZipCode,
            Keyword = request.Keyword ?? request.PropertySearch,

            // Coordinate filters
            MinLatitude = request.MinLatitude,
            MaxLatitude = request.MaxLatitude,
            MinLongitude = request.MinLongitude,
            MaxLongitude = request.MaxLongitude,

            // Property type filters
            AcquisitionTypeIds = request.PropertyType ?? request.AcquisitionCriteriaTypes,
            AcquisitionSubTypeIds = request.PropertyFilter ?? request.AcquisitionCriteriaSubTypes,

            // Price filters
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice,
            MinPricePSF = request.MinPricePSF,
            MaxPricePSF = request.MaxPricePSF,

            // Size filters
            MinSqFeet = request.MinSqFeet,
            MaxSqFeet = request.MaxSqFeet,
            MinAcres = request.MinAcres ?? request.MinLotSize,
            MaxAcres = request.MaxAcres ?? request.MaxLotSize,

            // Financial filters
            MinCapRate = request.MinCapRate,
            MaxCapRate = request.MaxCapRate,
            MinNOI = request.MinNOI,
            MaxNOI = request.MaxNOI,
            MinWalt = request.MinWalt,
            MaxWalt = request.MaxWalt,
            MinOccupancy = request.MinOccupancy,
            MaxOccupancy = request.MaxOccupancy,

            // Year built filters
            MinYearBuilt = request.MinYearBuilt,
            MaxYearBuilt = request.MaxYearBuilt,

            // Days on market filters
            DayOnMarketFrom = request.DayOnMarketFrom,
            DayOnMarketTo = request.DayOnMarketTo,

            // User context
            UserId = request.UserId,

            // Pagination
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,

            // Sorting
            SortColumn = request.SortColumn,
            SortOrder = request.SortOrder
        };

        var (results, totalCount) = await _propertyRepository.AdvancedSearchAsync(filter, ct);

        var items = results.Select(r => MapToResponseModel(r)).ToList();

        var pagedResult = new PagedResult<PropertyResponseModel>(
            items,
            totalCount,
            request.PageNumber,
            request.PageSize
        );

        return Result<PagedResult<PropertyResponseModel>>.Success(pagedResult);
    }

    private static PropertyResponseModel MapToResponseModel(PropertySearchResult result)
    {
        var p = result.Property;
        var response = new PropertyResponseModel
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
            UpdatedAt = p.UpdatedAt,
            IsFavorite = result.IsFavorite,
            DaysOnMarket = result.DaysOnMarket,
            FeaturedHome = p.FeaturedHome,
            PrivateList = p.PrivateList,
            DisplayOrder = p.DisplayOrder,
            Occupancy = p.Occupancy,
            MainVideo = p.MainVideo,
            EntityStatusId = p.EntityStatusId
        };

        // Map address if available (flattened)
        if (result.Address != null)
        {
            response.Address1 = result.Address.Address1;
            response.Address2 = result.Address.Address2;
            response.City = result.Address.City;
            response.State = result.Address.State;
            response.ZipCode = result.Address.ZipCode;
            response.Latitude = result.Address.Latitude;
            response.Longitude = result.Address.Longitude;
        }

        // Map financial details if available (flattened)
        if (result.FinancialDetails != null)
        {
            response.AskingPrice = result.FinancialDetails.AskingPrice;
            response.PricePSF = result.FinancialDetails.PricePSF;
            response.Year1CapRate = result.FinancialDetails.Year1CapRate;
            response.Year1NOI = result.FinancialDetails.Year1NOI;
            response.Walt = result.FinancialDetails.Walt;
        }

        return response;
    }
}

