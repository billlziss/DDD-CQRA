using PropertyService.Domain.Exceptions;
using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents tenancy information for a property.
/// A property can have multiple tenancy records (one per address).
/// </summary>
public sealed class PropertyTenancy : Entity<PropertyTenancyId>, IAuditable
{
    public PropertyId PropertyId { get; private set; }
    public PropertyAddressId? PropertyAddressId { get; private set; }
    
    public string? Tenancy { get; private set; }
    public int? NumberOfTenants { get; private set; }
    public int? Units { get; private set; }
    public int? TenancyTypeId { get; private set; }
    
    // Audit
    public int CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PropertyTenancy() { } // EF Core

    public static PropertyTenancy Create(
        PropertyId propertyId,
        int createdBy,
        string? tenancy = null,
        PropertyAddressId? propertyAddressId = null,
        int? numberOfTenants = null,
        int? units = null,
        int? tenancyTypeId = null)
    {
        return new PropertyTenancy
        {
            Id = PropertyTenancyId.Create(),
            PropertyId = propertyId,
            PropertyAddressId = propertyAddressId,
            Tenancy = tenancy,
            NumberOfTenants = numberOfTenants,
            Units = units,
            TenancyTypeId = tenancyTypeId,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string? tenancy = null,
        int? numberOfTenants = null,
        int? units = null,
        int? tenancyTypeId = null,
        int? updatedBy = null)
    {
        if (tenancy != null) Tenancy = tenancy;
        if (numberOfTenants.HasValue) NumberOfTenants = numberOfTenants;
        if (units.HasValue) Units = units;
        if (tenancyTypeId.HasValue) TenancyTypeId = tenancyTypeId;
        if (updatedBy.HasValue) UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Strongly-typed identifier for property tenancy.
/// </summary>
public sealed record PropertyTenancyId : StronglyTypedIntId
{
    private PropertyTenancyId(int value) : base(value) { }

    public static PropertyTenancyId From(int value)
    {
        if (value <= 0)
            throw new PropertyDomainException("Property Tenancy ID must be greater than zero");
        return new PropertyTenancyId(value);
    }

    public static PropertyTenancyId Create() => new PropertyTenancyId(0);
}

