using PropertyService.Domain.Exceptions;
using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents financial details for a property.
/// Each property has one financial details record.
/// </summary>
public sealed class PropertyFinancialDetails : Entity<PropertyFinancialDetailsId>, IAuditable
{
    public PropertyId PropertyId { get; private set; }
    
    // Pricing
    public decimal? Price { get; private set; }
    public decimal? PricePSF { get; private set; }
    public decimal AskingPrice { get; private set; }
    public decimal? AcresPrice { get; private set; }
    public bool IsUnpriced { get; private set; }
    public bool IsConfidential { get; private set; }
    public bool IsSaleConfidentialPSF { get; private set; }
    
    // Cap Rates
    public decimal? T12CapRate { get; private set; }
    public decimal? InPlaceCapRate { get; private set; }
    public decimal? Year1CapRate { get; private set; }
    public decimal? MarkToMarketCapRate { get; private set; }
    public decimal? StabilizedCapRate { get; private set; }
    
    // NOI
    public int? InPlaceNOI { get; private set; }
    public int? Year1NOI { get; private set; }
    public int? T12NOI { get; private set; }
    public int? StabilizedNOI { get; private set; }
    
    // Rents
    public string? InPlaceRents { get; private set; }
    public string? MarketRents { get; private set; }
    public decimal? AvgInPlaceRentsBelowMarket { get; private set; }
    
    // Investment Metrics
    public int? InvestmentPeriod { get; private set; }
    public decimal? LeveredIRR { get; private set; }
    public decimal? UnleveredIRR { get; private set; }
    public decimal? ReturnOnCost { get; private set; }
    public decimal? CashOnCash { get; private set; }
    public decimal? Yr10EquityMultiple { get; private set; }
    public string? YrlRR10 { get; private set; }
    
    // GRM
    public decimal? GRM { get; private set; }
    public decimal? PotentialGRM { get; private set; }
    
    // Other
    public decimal? Walt { get; private set; }
    public decimal? CapitalInvested { get; private set; }
    
    // Hotel-specific
    public decimal? ADR { get; private set; }
    public decimal? RevPAR { get; private set; }
    
    // Audit
    public int CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PropertyFinancialDetails() { } // EF Core

    public static PropertyFinancialDetails Create(
        PropertyId propertyId,
        decimal askingPrice,
        int createdBy,
        bool isUnpriced = false,
        bool isConfidential = false)
    {
        return new PropertyFinancialDetails
        {
            Id = PropertyFinancialDetailsId.Create(),
            PropertyId = propertyId,
            AskingPrice = askingPrice,
            IsUnpriced = isUnpriced,
            IsConfidential = isConfidential,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        decimal? askingPrice = null,
        decimal? price = null,
        decimal? pricePSF = null,
        decimal? acresPrice = null,
        bool? isUnpriced = null,
        bool? isConfidential = null,
        bool? isSaleConfidentialPSF = null,
        decimal? t12CapRate = null,
        decimal? inPlaceCapRate = null,
        decimal? year1CapRate = null,
        decimal? markToMarketCapRate = null,
        decimal? stabilizedCapRate = null,
        int? inPlaceNOI = null,
        int? year1NOI = null,
        int? t12NOI = null,
        int? stabilizedNOI = null,
        string? inPlaceRents = null,
        string? marketRents = null,
        decimal? avgInPlaceRentsBelowMarket = null,
        int? investmentPeriod = null,
        decimal? leveredIRR = null,
        decimal? unleveredIRR = null,
        decimal? returnOnCost = null,
        decimal? cashOnCash = null,
        decimal? yr10EquityMultiple = null,
        string? yrlRR10 = null,
        decimal? grm = null,
        decimal? potentialGRM = null,
        decimal? walt = null,
        decimal? capitalInvested = null,
        decimal? adr = null,
        decimal? revPAR = null,
        int? updatedBy = null)
    {
        if (askingPrice.HasValue) AskingPrice = askingPrice.Value;
        if (price.HasValue) Price = price;
        if (pricePSF.HasValue) PricePSF = pricePSF;
        if (acresPrice.HasValue) AcresPrice = acresPrice;
        if (isUnpriced.HasValue) IsUnpriced = isUnpriced.Value;
        if (isConfidential.HasValue) IsConfidential = isConfidential.Value;
        if (isSaleConfidentialPSF.HasValue) IsSaleConfidentialPSF = isSaleConfidentialPSF.Value;
        if (t12CapRate.HasValue) T12CapRate = t12CapRate;
        if (inPlaceCapRate.HasValue) InPlaceCapRate = inPlaceCapRate;
        if (year1CapRate.HasValue) Year1CapRate = year1CapRate;
        if (markToMarketCapRate.HasValue) MarkToMarketCapRate = markToMarketCapRate;
        if (stabilizedCapRate.HasValue) StabilizedCapRate = stabilizedCapRate;
        if (inPlaceNOI.HasValue) InPlaceNOI = inPlaceNOI;
        if (year1NOI.HasValue) Year1NOI = year1NOI;
        if (t12NOI.HasValue) T12NOI = t12NOI;
        if (stabilizedNOI.HasValue) StabilizedNOI = stabilizedNOI;
        if (inPlaceRents != null) InPlaceRents = inPlaceRents;
        if (marketRents != null) MarketRents = marketRents;
        if (avgInPlaceRentsBelowMarket.HasValue) AvgInPlaceRentsBelowMarket = avgInPlaceRentsBelowMarket;
        if (investmentPeriod.HasValue) InvestmentPeriod = investmentPeriod;
        if (leveredIRR.HasValue) LeveredIRR = leveredIRR;
        if (unleveredIRR.HasValue) UnleveredIRR = unleveredIRR;
        if (returnOnCost.HasValue) ReturnOnCost = returnOnCost;
        if (cashOnCash.HasValue) CashOnCash = cashOnCash;
        if (yr10EquityMultiple.HasValue) Yr10EquityMultiple = yr10EquityMultiple;
        if (yrlRR10 != null) YrlRR10 = yrlRR10;
        if (grm.HasValue) GRM = grm;
        if (potentialGRM.HasValue) PotentialGRM = potentialGRM;
        if (walt.HasValue) Walt = walt;
        if (capitalInvested.HasValue) CapitalInvested = capitalInvested;
        if (adr.HasValue) ADR = adr;
        if (revPAR.HasValue) RevPAR = revPAR;
        if (updatedBy.HasValue) UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Strongly-typed identifier for property financial details.
/// </summary>
public sealed record PropertyFinancialDetailsId : StronglyTypedIntId
{
    private PropertyFinancialDetailsId(int value) : base(value) { }

    public static PropertyFinancialDetailsId From(int value)
    {
        if (value <= 0)
            throw new PropertyDomainException("Property Financial Details ID must be greater than zero");
        return new PropertyFinancialDetailsId(value);
    }

    public static PropertyFinancialDetailsId Create() => new PropertyFinancialDetailsId(0);
}

