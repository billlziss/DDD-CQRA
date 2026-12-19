using PropertyService.Domain.Exceptions;
using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a property image entity.
/// A property can have multiple images.
/// </summary>
public sealed class PropertyImage : Entity<PropertyImageId>, IAuditable
{
    public PropertyId PropertyId { get; private set; }
    
    // Image properties
    public string? ImageURL { get; private set; }
    public string? Filename { get; private set; }
    public string? Thumbnail { get; private set; }
    public string? ImageAltText { get; private set; }
    
    public int ImageOrder { get; private set; }
    public int ImageMode { get; private set; }
    public bool IsUploaded { get; private set; }
    public bool IsDeleted { get; private set; }
    
    // Audit
    public int CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PropertyImage() { } // EF Core

    public static PropertyImage Create(
        PropertyId propertyId,
        string filename,
        int createdBy,
        string? imageUrl = null,
        string? thumbnail = null,
        string? imageAltText = null,
        int imageOrder = 0,
        int imageMode = 0)
    {
        return new PropertyImage
        {
            Id = PropertyImageId.Create(),
            PropertyId = propertyId,
            Filename = filename,
            ImageURL = imageUrl,
            Thumbnail = thumbnail,
            ImageAltText = imageAltText,
            ImageOrder = imageOrder,
            ImageMode = imageMode,
            IsUploaded = false,
            IsDeleted = false,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string? filename = null,
        string? imageUrl = null,
        string? thumbnail = null,
        string? imageAltText = null,
        int? imageOrder = null,
        int? imageMode = null,
        bool? isUploaded = null,
        int? updatedBy = null)
    {
        if (filename != null) Filename = filename;
        if (imageUrl != null) ImageURL = imageUrl;
        if (thumbnail != null) Thumbnail = thumbnail;
        if (imageAltText != null) ImageAltText = imageAltText;
        if (imageOrder.HasValue) ImageOrder = imageOrder.Value;
        if (imageMode.HasValue) ImageMode = imageMode.Value;
        if (isUploaded.HasValue) IsUploaded = isUploaded.Value;
        if (updatedBy.HasValue) UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Strongly-typed identifier for property images.
/// </summary>
public sealed record PropertyImageId : StronglyTypedIntId
{
    private PropertyImageId(int value) : base(value) { }

    public static PropertyImageId From(int value)
    {
        if (value <= 0)
            throw new PropertyDomainException("Property Image ID must be greater than zero");
        return new PropertyImageId(value);
    }

    public static PropertyImageId Create() => new PropertyImageId(0);
}

