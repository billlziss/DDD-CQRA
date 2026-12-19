using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a property address entity.
/// A property can have multiple addresses.
/// </summary>
public sealed class PropertyAddress : Entity<PropertyAddressId>, IAuditable
{
    public PropertyId PropertyId { get; private set; }
    
    // Address fields
    public string? Address1 { get; private set; }
    public string? Address2 { get; private set; }
    public string? City { get; private set; }
    public string? State { get; private set; }
    public string? Country { get; private set; }
    public string? ZipCode { get; private set; }
    public string? SubMarket { get; private set; }
    
    // Location coordinates
    public decimal? Latitude { get; private set; }
    public decimal? Longitude { get; private set; }
    
    // Soft delete
    public bool IsDeleted { get; private set; }
    public int? DeletedBy { get; private set; }
    public DateTime? DeletedDate { get; private set; }
    
    // Audit
    public int CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PropertyAddress() { } // EF Core

    public static PropertyAddress Create(
        PropertyId propertyId,
        string? address1,
        string? city,
        string? state,
        string? zipCode,
        int createdBy,
        string? address2 = null,
        string? country = null,
        decimal? latitude = null,
        decimal? longitude = null,
        string? subMarket = null)
    {
        return new PropertyAddress
        {
            Id = PropertyAddressId.Create(),
            PropertyId = propertyId,
            Address1 = address1,
            Address2 = address2,
            City = city,
            State = state,
            Country = country ?? "USA",
            ZipCode = zipCode,
            SubMarket = subMarket,
            Latitude = latitude,
            Longitude = longitude,
            IsDeleted = false,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string? address1 = null,
        string? address2 = null,
        string? city = null,
        string? state = null,
        string? zipCode = null,
        string? country = null,
        string? subMarket = null,
        decimal? latitude = null,
        decimal? longitude = null,
        int? updatedBy = null)
    {
        if (address1 != null) Address1 = address1;
        if (address2 != null) Address2 = address2;
        if (city != null) City = city;
        if (state != null) State = state;
        if (zipCode != null) ZipCode = zipCode;
        if (country != null) Country = country;
        if (subMarket != null) SubMarket = subMarket;
        if (latitude.HasValue) Latitude = latitude;
        if (longitude.HasValue) Longitude = longitude;
        if (updatedBy.HasValue) UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete(int deletedBy)
    {
        IsDeleted = true;
        DeletedBy = deletedBy;
        DeletedDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}

