using PropertyService.Domain.Entities;
using PropertyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the PropertyFinancialDetails entity.
/// Maps to existing PropertyFinancialDetails table in datum_api database.
/// </summary>
public class PropertyFinancialDetailsEntityConfiguration : IEntityTypeConfiguration<PropertyFinancialDetails>
{
    public void Configure(EntityTypeBuilder<PropertyFinancialDetails> builder)
    {
        builder.ToTable("PropertyFinancialDetails");

        // Configure PropertyFinancialDetailsId as primary key with value object conversion
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? PropertyFinancialDetailsId.Create() : PropertyFinancialDetailsId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        // CRITICAL: Tell EF Core to NEVER include Id in INSERT statements
        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        // PropertyId foreign key with value object conversion
        builder.Property(x => x.PropertyId)
            .HasConversion(
                id => id.Value,
                value => PropertyId.From(value))
            .HasColumnName("PropertyId")
            .IsRequired();

        // Pricing
        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)");
        builder.Property(x => x.PricePSF)
            .HasColumnType("decimal(18,2)");
        builder.Property(x => x.AskingPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        builder.Property(x => x.AcresPrice)
            .HasColumnType("decimal(18,2)");
        builder.Property(x => x.IsUnpriced);
        builder.Property(x => x.IsConfidential);
        builder.Property(x => x.IsSaleConfidentialPSF);

        // Cap Rates
        builder.Property(x => x.T12CapRate)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.InPlaceCapRate)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.Year1CapRate)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.MarkToMarketCapRate)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.StabilizedCapRate)
            .HasColumnType("decimal(18,4)");

        // NOI
        builder.Property(x => x.InPlaceNOI);
        builder.Property(x => x.Year1NOI);
        builder.Property(x => x.T12NOI);
        builder.Property(x => x.StabilizedNOI);

        // Rents
        builder.Property(x => x.InPlaceRents)
            .HasMaxLength(100);
        builder.Property(x => x.MarketRents)
            .HasMaxLength(100);
        builder.Property(x => x.AvgInPlaceRentsBelowMarket)
            .HasColumnType("decimal(18,2)");

        // Investment Metrics
        builder.Property(x => x.InvestmentPeriod);
        builder.Property(x => x.LeveredIRR)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.UnleveredIRR)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.ReturnOnCost)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.CashOnCash)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.Yr10EquityMultiple)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.YrlRR10)
            .HasMaxLength(50);

        // GRM
        builder.Property(x => x.GRM)
            .HasColumnType("decimal(18,4)");
        builder.Property(x => x.PotentialGRM)
            .HasColumnType("decimal(18,4)");

        // Other
        builder.Property(x => x.Walt)
            .HasColumnType("decimal(18,2)");
        builder.Property(x => x.CapitalInvested)
            .HasColumnType("decimal(18,2)");

        // Hotel-specific
        builder.Property(x => x.ADR)
            .HasColumnType("decimal(18,2)");
        builder.Property(x => x.RevPAR)
            .HasColumnType("decimal(18,2)");

        // Audit
        builder.Property(x => x.CreatedBy)
            .IsRequired();
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedDate")
            .IsRequired();
        builder.Property(x => x.UpdatedAt)
            .HasColumnName("ModifiedDate");

        // Indexes
        builder.HasIndex(x => x.PropertyId)
            .IsUnique();
    }
}
