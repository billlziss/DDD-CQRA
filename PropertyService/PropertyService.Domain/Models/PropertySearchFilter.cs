namespace PropertyService.Domain.Models;

/// <summary>
/// Filter model for property search operations.
/// Contains all filter criteria from datum_child_api.
/// </summary>
public class PropertySearchFilter
{
    // Basic filters
    public int? ConfigurationId { get; set; }
    public int? PropertyStatusId { get; set; }
    public int? EntityStatusId { get; set; }
    public bool? IsFeatured { get; set; }

    // Location filters
    public List<string>? States { get; set; }
    public List<string>? Cities { get; set; }
    public string? ZipCode { get; set; }
    public string? Keyword { get; set; }
    public decimal? MinLatitude { get; set; }
    public decimal? MaxLatitude { get; set; }
    public decimal? MinLongitude { get; set; }
    public decimal? MaxLongitude { get; set; }

    // Property type filters
    public List<int>? AcquisitionTypeIds { get; set; }
    public List<int>? AcquisitionSubTypeIds { get; set; }
    public int? PropertyListingType { get; set; } // 0 = Sales, 1 = Lease
    public string? LeaseType { get; set; }

    // Price filters
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinPricePSF { get; set; }
    public decimal? MaxPricePSF { get; set; }

    // Size filters
    public decimal? MinSqFeet { get; set; }
    public decimal? MaxSqFeet { get; set; }
    public decimal? MinAcres { get; set; }
    public decimal? MaxAcres { get; set; }

    // Financial filters
    public decimal? MinCapRate { get; set; }
    public decimal? MaxCapRate { get; set; }
    public decimal? MinNOI { get; set; }
    public decimal? MaxNOI { get; set; }
    public decimal? MinWalt { get; set; }
    public decimal? MaxWalt { get; set; }
    public decimal? MinOccupancy { get; set; }
    public decimal? MaxOccupancy { get; set; }

    // Year built filters
    public int? MinYearBuilt { get; set; }
    public int? MaxYearBuilt { get; set; }

    // Days on market filters
    public int? DayOnMarketFrom { get; set; }
    public int? DayOnMarketTo { get; set; }

    // User context for favorites
    public int? UserId { get; set; }

    // Pagination
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    // Sorting
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; } = "asc";
}
