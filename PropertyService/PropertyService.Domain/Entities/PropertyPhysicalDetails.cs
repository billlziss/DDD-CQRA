using PropertyService.Domain.Exceptions;
using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents physical details for a property.
/// A property can have multiple physical details (one per address).
/// </summary>
public sealed class PropertyPhysicalDetails : Entity<PropertyPhysicalDetailsId>, IAuditable
{
    public PropertyId PropertyId { get; private set; }
    public PropertyAddressId? PropertyAddressId { get; private set; }
    
    // Basic physical properties
    public string? Building { get; private set; }
    public decimal SqFeet { get; private set; }
    public short? YearBuilt { get; private set; }
    public int? YearRenovated { get; private set; }
    public decimal LotSize { get; private set; }
    public string? Stories { get; private set; }
    public string? FloorPlates { get; private set; }
    public string? Elevators { get; private set; }
    
    // Parking
    public string? ParkingRatio { get; private set; }
    public int? TotalParking { get; private set; }
    public int? ParkingStalls { get; private set; }
    
    // Zoning
    public string? ZoningType { get; private set; }
    public int? ZoningTypeId { get; private set; }
    
    // Building class
    public int? BuildingClassId { get; private set; }
    
    // Space details
    public decimal? AvailableSpace { get; private set; }
    public int? Occupancy { get; private set; }
    public decimal? LoadFactorPercent { get; private set; }
    public decimal? OperatingExpensesPerSF { get; private set; }
    
    // Property identifiers
    public string? APN { get; private set; }
    public int? OwnershipInterestTypeId { get; private set; }
    
    // Office-specific
    public decimal? OfficePercentage { get; private set; }
    
    // Warehouse/Industrial-specific
    public string? ClearHeightMinMax { get; private set; }
    public int? DockHighDoors { get; private set; }
    public int? GradeLevelDoors { get; private set; }
    public string? ColumnSpacingFt { get; private set; }
    public int? TruckCourtDepthFt { get; private set; }
    public decimal? OutdoorStorageSF { get; private set; }
    public decimal? FloorLoadingPSF { get; private set; }
    public int? SprinklerTypeId { get; private set; }
    public string? PowerSupply { get; private set; }
    public decimal? InlineSF { get; private set; }
    public int? FrontageFt { get; private set; }
    public int? TrafficCount { get; private set; }
    public string? CoTenancyClauses { get; private set; }
    public int? SignageRightsId { get; private set; }
    
    // Retail-specific
    public int? AvgUnitSizeSf { get; private set; }
    public decimal? AvgRentMo { get; private set; }
    public decimal? TwelveMonthLeaseExp { get; private set; }
    
    // Land-specific
    public decimal? DevelopableAcres { get; private set; }
    public int? EntitlementId { get; private set; }
    public int? TopographyId { get; private set; }
    public string? AccessFrontage { get; private set; }
    public string? HighestBestUse { get; private set; }
    public string? LotDimensions { get; private set; }
    
    // Medical-specific
    public int? Beds { get; private set; }
    public int? Rooms { get; private set; }
    public int? OperatingRooms { get; private set; }
    public int? MeetingSpaceSf { get; private set; }
    public string? FbOutlets { get; private set; }
    public int? ClimateControlledId { get; private set; }
    public int? DriveupAccessId { get; private set; }
    
    // Data Center-specific
    public decimal? PueRatio { get; private set; }
    public decimal? PowerCapacityMw { get; private set; }
    public decimal? AvailablePowerMw { get; private set; }
    public int? CoolingRedundancyId { get; private set; }
    public int? GeneratorBackupId { get; private set; }
    
    // Studio/Sound Stage-specific
    public int? NoOfStages { get; private set; }
    public int? CeilingHeightFt { get; private set; }
    public int? LoadingDockId { get; private set; }
    public int? PowerSupplyAmps { get; private set; }
    public int? DressingRooms { get; private set; }
    public int? OfficeSf { get; private set; }
    public int? PetPolicyId { get; private set; }
    
    // Multi-family/Retail
    public decimal? GrossLeasableArea { get; private set; }
    public decimal? AvailableGLA { get; private set; }
    public decimal? TotalUnits { get; private set; }
    public decimal? AvailableUnits { get; private set; }
    public decimal? TotalAcres { get; private set; }
    public decimal? BuildingSF { get; private set; }
    public decimal? AvailableBuildingSF { get; private set; }
    public int? TotalRooms { get; private set; }
    public int? AvailableRooms { get; private set; }
    
    // Data Center/Office
    public decimal? WhiteSpaceSF { get; private set; }
    public decimal? AvailableWhiteSpaceSF { get; private set; }
    
    // Studio
    public decimal? StageSF { get; private set; }
    public decimal? AvailableStageSF { get; private set; }
    
    public int? SortOrder { get; private set; }
    
    // Audit
    public int CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PropertyPhysicalDetails() { } // EF Core

    public static PropertyPhysicalDetails Create(
        PropertyId propertyId,
        decimal sqFeet,
        int createdBy,
        PropertyAddressId? propertyAddressId = null)
    {
        return new PropertyPhysicalDetails
        {
            Id = PropertyPhysicalDetailsId.Create(),
            PropertyId = propertyId,
            PropertyAddressId = propertyAddressId,
            SqFeet = sqFeet,
            LotSize = 0,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string? building = null,
        decimal? sqFeet = null,
        short? yearBuilt = null,
        int? yearRenovated = null,
        decimal? lotSize = null,
        string? stories = null,
        string? floorPlates = null,
        string? elevators = null,
        string? parkingRatio = null,
        int? totalParking = null,
        int? parkingStalls = null,
        string? zoningType = null,
        int? zoningTypeId = null,
        int? buildingClassId = null,
        decimal? availableSpace = null,
        int? occupancy = null,
        decimal? loadFactorPercent = null,
        decimal? operatingExpensesPerSF = null,
        string? apn = null,
        int? ownershipInterestTypeId = null,
        int? updatedBy = null)
    {
        if (building != null) Building = building;
        if (sqFeet.HasValue) SqFeet = sqFeet.Value;
        if (yearBuilt.HasValue) YearBuilt = yearBuilt;
        if (yearRenovated.HasValue) YearRenovated = yearRenovated;
        if (lotSize.HasValue) LotSize = lotSize.Value;
        if (stories != null) Stories = stories;
        if (floorPlates != null) FloorPlates = floorPlates;
        if (elevators != null) Elevators = elevators;
        if (parkingRatio != null) ParkingRatio = parkingRatio;
        if (totalParking.HasValue) TotalParking = totalParking;
        if (parkingStalls.HasValue) ParkingStalls = parkingStalls;
        if (zoningType != null) ZoningType = zoningType;
        if (zoningTypeId.HasValue) ZoningTypeId = zoningTypeId;
        if (buildingClassId.HasValue) BuildingClassId = buildingClassId;
        if (availableSpace.HasValue) AvailableSpace = availableSpace;
        if (occupancy.HasValue) Occupancy = occupancy;
        if (loadFactorPercent.HasValue) LoadFactorPercent = loadFactorPercent;
        if (operatingExpensesPerSF.HasValue) OperatingExpensesPerSF = operatingExpensesPerSF;
        if (apn != null) APN = apn;
        if (ownershipInterestTypeId.HasValue) OwnershipInterestTypeId = ownershipInterestTypeId;
        if (updatedBy.HasValue) UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Strongly-typed identifier for property physical details.
/// </summary>
public sealed record PropertyPhysicalDetailsId : StronglyTypedIntId
{
    private PropertyPhysicalDetailsId(int value) : base(value) { }

    public static PropertyPhysicalDetailsId From(int value)
    {
        if (value <= 0)
            throw new PropertyDomainException("Property Physical Details ID must be greater than zero");
        return new PropertyPhysicalDetailsId(value);
    }

    public static PropertyPhysicalDetailsId Create() => new PropertyPhysicalDetailsId(0);
}

