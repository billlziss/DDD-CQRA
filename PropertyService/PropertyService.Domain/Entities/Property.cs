using PropertyService.Domain.Events;
using PropertyService.Domain.Exceptions;
using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a Property aggregate root.
/// Property is the primary entity for real estate listings.
///
/// Business Rules:
/// - Property must have a name
/// - Property must have at least one address
/// - Property status determines visibility
/// - HashId is used for public-facing URLs
///
/// </summary>
public sealed class Property : AggregateRoot<PropertyId>, IAuditable
{
    private readonly List<IDomainEvent> _domainEvents = new();

    // Core Properties
    public string Name { get; private set; } = string.Empty;
    public string? Title { get; private set; }
    public string? MetaDescription { get; private set; }
    public string? PropertyContent { get; private set; }
    public string? CDDescription { get; private set; }
    
    // Images
    public string? FeaturedImage { get; private set; }
    public string? BannerImage { get; private set; }
    public string? FeaturedImageAltText { get; private set; }
    public string? BannerImageAltText { get; private set; }
    
    // URLs and Slugs
    public string? URLSlug { get; private set; }
    public string? PrivateURL { get; private set; }
    public string? PrivateURLSlug { get; private set; }
    public string? HashId { get; private set; }
    
    // Status and Visibility
    public int? PropertyStatusId { get; private set; }
    public DateTime StatusDate { get; private set; }
    public int EntityStatusId { get; private set; }
    public int SaveStatusId { get; private set; }
    public int FeaturedHome { get; private set; }
    public int PrivateList { get; private set; }
    public int DisplayOrder { get; private set; }
    public int FeaturedCloseDeal { get; private set; }
    public int FeaturedCloseDealOrder { get; private set; }
    
    // Additional Properties
    public int Occupancy { get; private set; }
    public string? APN { get; private set; }
    public string? MainVideo { get; private set; }
    public DateTime? ReportDate { get; private set; }
    
    // Configuration and Multi-tenancy
    public int? ConfigurationId { get; private set; }
    
    // Collaboration
    public bool? IsCollab { get; private set; }
    public short CollabStatus { get; private set; }
    
    // Video Settings
    public bool ShowVideoInPageBanner { get; private set; }
    public bool ShowVideoInPhotoReel { get; private set; }
    
    // Image Rights
    public bool IsImageRight { get; private set; }
    public DateTime ImageRightDate { get; private set; }
    public int ImageRightBy { get; private set; }
    
    // Type References
    public int EncumbranceTypeId { get; private set; }
    public int HotelAssetTypeId { get; private set; }
    public int HotelClassificationTypeId { get; private set; }
    public int LaborTypeId { get; private set; }
    public int OwnershipInterestTypeId { get; private set; }
    public int? LeaseCategoryId { get; private set; }
    
    // Flags
    public bool? IsMigrated { get; private set; }
    public bool? IsDocumentVaultNotificationEnabled { get; private set; }
    public bool? IsCustomWebsite { get; private set; }
    
    // Audit
    public int CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    
    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    // Legacy property for backward compatibility
    public DateTime CreatedDate
    {
        get => CreatedAt;
        private set => CreatedAt = value;
    }
    
    public DateTime? ModifiedDate
    {
        get => UpdatedAt;
        private set => UpdatedAt = value;
    }

    private Property() { } // EF Core parameterless constructor

    /// <summary>
    /// Creates a new Property with the specified parameters.
    /// </summary>
    public static Property Create(
        string name,
        int createdBy,
        int? configurationId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new PropertyDomainException("Property name is required");

        var property = new Property
        {
            Id = PropertyId.Create(),
            Name = name.Trim(),
            CreatedBy = createdBy,
            ConfigurationId = configurationId,
            EntityStatusId = 1, // Active by default
            StatusDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            FeaturedHome = 0,
            PrivateList = 0,
            DisplayOrder = 0,
            FeaturedCloseDeal = 0,
            FeaturedCloseDealOrder = 0,
            Occupancy = 0,
            SaveStatusId = 1,
            ShowVideoInPageBanner = false,
            ShowVideoInPhotoReel = false,
            IsImageRight = false,
            ImageRightDate = DateTime.MinValue,
            ImageRightBy = 0,
            EncumbranceTypeId = 0,
            HotelAssetTypeId = 0,
            HotelClassificationTypeId = 0,
            LaborTypeId = 0,
            OwnershipInterestTypeId = 0,
            CollabStatus = 0
        };

        property.AddDomainEvent(new PropertyCreatedEvent
        {
            PropertyId = property.Id.Value,
            Name = property.Name,
            CreatedBy = property.CreatedBy,
            ConfigurationId = property.ConfigurationId
        });

        return property;
    }

    /// <summary>
    /// Updates the property's basic information.
    /// </summary>
    public void UpdateBasicInfo(
        string? title = null,
        string? metaDescription = null,
        string? propertyContent = null,
        string? cdDescription = null,
        int? updatedBy = null)
    {
        if (title != null)
            Title = title;
        if (metaDescription != null)
            MetaDescription = metaDescription;
        if (propertyContent != null)
            PropertyContent = propertyContent;
        if (cdDescription != null)
            CDDescription = cdDescription;
        if (updatedBy.HasValue)
            UpdatedBy = updatedBy.Value;

        UpdatedAt = DateTime.UtcNow;
        ModifiedDate = UpdatedAt;

        AddDomainEvent(new PropertyUpdatedEvent
        {
            PropertyId = Id.Value,
            Name = Name,
            UpdatedBy = UpdatedBy
        });
    }

    /// <summary>
    /// Sets the property's hash ID for public URLs.
    /// </summary>
    public void SetHashId(string hashId)
    {
        if (string.IsNullOrWhiteSpace(hashId))
            throw new PropertyDomainException("Hash ID cannot be null or empty");

        HashId = hashId;
        UpdatedAt = DateTime.UtcNow;
        ModifiedDate = UpdatedAt;
    }

    /// <summary>
    /// Sets the property's URL slug.
    /// </summary>
    public void SetURLSlug(string? urlSlug)
    {
        URLSlug = urlSlug;
        UpdatedAt = DateTime.UtcNow;
        ModifiedDate = UpdatedAt;
    }

    /// <summary>
    /// Sets the property's featured image.
    /// </summary>
    public void SetFeaturedImage(string? imageUrl, string? altText = null)
    {
        FeaturedImage = imageUrl;
        if (altText != null)
            FeaturedImageAltText = altText;
        UpdatedAt = DateTime.UtcNow;
        ModifiedDate = UpdatedAt;
    }

    /// <summary>
    /// Sets the property's banner image.
    /// </summary>
    public void SetBannerImage(string? imageUrl, string? altText = null)
    {
        BannerImage = imageUrl;
        if (altText != null)
            BannerImageAltText = altText;
        UpdatedAt = DateTime.UtcNow;
        ModifiedDate = UpdatedAt;
    }

    /// <summary>
    /// Updates the property status.
    /// </summary>
    public void UpdateStatus(int propertyStatusId)
    {
        PropertyStatusId = propertyStatusId;
        StatusDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        ModifiedDate = UpdatedAt;
    }

    /// <summary>
    /// Marks the property as viewed.
    /// </summary>
    public void RecordView(int? userId = null, string? userIpAddress = null)
    {
        AddDomainEvent(new PropertyViewedEvent
        {
            PropertyId = Id.Value,
            UserId = userId,
            UserIpAddress = userIpAddress
        });
    }

    private void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
}

