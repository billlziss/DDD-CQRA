using Datum.Shared.Api;
using Datum.Shared.Application;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to search properties with filtering and pagination.
/// Supports both basic and advanced filtering.
/// </summary>
public class SearchPropertiesQuery : IRequest<Result<PagedResult<PropertyResponseModel>>>
{
    // Basic filters
    public int? ConfigurationId { get; set; }
    public int? PropertyStatusId { get; set; }
    public int? EntityStatusId { get; set; }
    public bool? IsFeatured { get; set; }
    
    // Location filters
    public string? Locations { get; set; }
    public List<string>? AdvancedLocations { get; set; }
    public string? Keyword { get; set; }
    public string? PropertySearch { get; set; }
    public List<string>? States { get; set; }
    public List<string>? Cities { get; set; }
    public string? ZipCode { get; set; }
    
    // Property type filters
    public List<int>? PropertyType { get; set; }
    public List<int>? PropertyFilter { get; set; }
    
    // Price filters
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinPricePSF { get; set; }
    public decimal? MaxPricePSF { get; set; }
    
    // Square footage filters
    public decimal? MinSqFeet { get; set; }
    public decimal? MaxSqFeet { get; set; }
    public decimal? MinLotSize { get; set; }
    public decimal? MaxLotSize { get; set; }
    public decimal? MinAcres { get; set; }
    public decimal? MaxAcres { get; set; }
    
    // Year built filters
    public int? MinYearBuilt { get; set; }
    public int? MaxYearBuilt { get; set; }
    
    // Days on market filters
    public int? DayOnMarketFrom { get; set; }
    public int? DayOnMarketTo { get; set; }
    
    // Financial filters
    public decimal? MinCapRate { get; set; }
    public decimal? MaxCapRate { get; set; }
    public decimal? MinNOI { get; set; }
    public decimal? MaxNOI { get; set; }
    public decimal? MinWalt { get; set; }
    public decimal? MaxWalt { get; set; }
    public decimal? MinOccupancy { get; set; }
    public decimal? MaxOccupancy { get; set; }

    // Coordinate filters (for map-based search)
    public decimal? MinLatitude { get; set; }
    public decimal? MaxLatitude { get; set; }
    public decimal? MinLongitude { get; set; }
    public decimal? MaxLongitude { get; set; }

    // User context for favorites
    public int? UserId { get; set; }

    // Acquisition criteria filters
    public List<int>? AcquisitionCriteriaTypes { get; set; }
    public List<int>? AcquisitionCriteriaSubTypes { get; set; }
    
    // Pagination
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    
    // Sorting
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; } = "asc";
}

