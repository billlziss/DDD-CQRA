namespace PropertyService.Application.Models;

/// <summary>
/// Response model for property data.
/// </summary>
public class PropertyResponseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? MetaDescription { get; set; }
    public string? PropertyContent { get; set; }
    public string? CDDescription { get; set; }
    public string? FeaturedImage { get; set; }
    public string? BannerImage { get; set; }
    public string? URLSlug { get; set; }
    public string? HashId { get; set; }
    public int? PropertyStatusId { get; set; }
    public DateTime StatusDate { get; set; }
    public int? ConfigurationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Additional properties from datum_child_api
    public bool IsFavorite { get; set; }
    public string? ListingStatus { get; set; }
    public string? SaveStatus { get; set; }
    public int FeaturedHome { get; set; }
    public int PrivateList { get; set; }
    public int DisplayOrder { get; set; }
    public int Occupancy { get; set; }
    public string? MainVideo { get; set; }
    public int EntityStatusId { get; set; }

    // Address (flattened)
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? ZipCode { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    // Financial Details (flattened)
    public decimal? AskingPrice { get; set; }
    public decimal? PricePSF { get; set; }
    public decimal? Year1CapRate { get; set; }
    public decimal? T12CapRate { get; set; }
    public int? Year1NOI { get; set; }
    public decimal? Walt { get; set; }
    public bool IsConfidential { get; set; }
    public bool IsUnpriced { get; set; }

    // Property Type
    public string? PropertyType { get; set; }
    public string? MainPropertyType { get; set; }

    // Highlights
    public List<PropertyHighlightModel>? PropertyHighlights { get; set; }

    // Agents
    public List<PropertyAgentModel>? Agents { get; set; }

    // Images
    public PropertyImagesModel? Images { get; set; }

    // Days on market
    public int? DaysOnMarket { get; set; }

    // Buyer/Seller (for closed deals)
    public string? Buyer { get; set; }
    public string? BuyerCompanyName { get; set; }
    public string? Seller { get; set; }
    public string? SellerCompanyName { get; set; }

    // Lease specific
    public string? LeaseType { get; set; }
}

/// <summary>
/// Property highlight model.
/// </summary>
public class PropertyHighlightModel
{
    public int Id { get; set; }
    public string? Icon { get; set; }
    public string? Field { get; set; }
    public string? DisplayLabel { get; set; }
    public string? Value { get; set; }
    public int SortingOrder { get; set; }
}

/// <summary>
/// Property agent model.
/// </summary>
public class PropertyAgentModel
{
    public int AgentId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Photo { get; set; }
    public bool IsNotificationEnabled { get; set; }
    public bool IsAdditionalAgent { get; set; }
}

/// <summary>
/// Property images model with different sizes.
/// </summary>
public class PropertyImagesModel
{
    public string? FeaturedImage { get; set; }
    public string? BannerImage { get; set; }
    public List<string>? OtherImages { get; set; }

    // Small size variants
    public PropertyImageSizeModel? SM { get; set; }

    // Large size variants
    public PropertyImageSizeModel? LG { get; set; }
}

/// <summary>
/// Property image size variant.
/// </summary>
public class PropertyImageSizeModel
{
    public string? FeaturedImage { get; set; }
    public string? BannerImage { get; set; }
    public List<string>? OtherImages { get; set; }
}

