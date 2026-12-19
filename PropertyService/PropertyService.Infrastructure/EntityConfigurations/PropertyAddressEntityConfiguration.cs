using PropertyService.Domain.Entities;
using PropertyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the PropertyAddress entity.
/// Maps to existing PropertyAddress table in datum_api database.
/// </summary>
public class PropertyAddressEntityConfiguration : IEntityTypeConfiguration<PropertyAddress>
{
    public void Configure(EntityTypeBuilder<PropertyAddress> builder)
    {
        builder.ToTable("PropertyAddress");

        // Configure PropertyAddressId as primary key with value object conversion
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? PropertyAddressId.Create() : PropertyAddressId.From(value))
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

        // Address fields
        builder.Property(x => x.Address1)
            .HasMaxLength(255);

        builder.Property(x => x.Address2)
            .HasMaxLength(255);

        builder.Property(x => x.City)
            .HasMaxLength(100);

        builder.Property(x => x.State)
            .HasMaxLength(100);

        builder.Property(x => x.Country)
            .HasMaxLength(100);

        builder.Property(x => x.ZipCode)
            .HasMaxLength(20);

        builder.Property(x => x.SubMarket)
            .HasMaxLength(100);

        // Location coordinates
        builder.Property(x => x.Latitude)
            .HasColumnType("decimal(18,8)");

        builder.Property(x => x.Longitude)
            .HasColumnType("decimal(18,8)");

        // Soft delete
        builder.Property(x => x.IsDeleted);
        builder.Property(x => x.DeletedBy);
        builder.Property(x => x.DeletedDate);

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
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => x.State)
            .HasFilter("[State] IS NOT NULL");
        builder.HasIndex(x => x.City)
            .HasFilter("[City] IS NOT NULL");
        builder.HasIndex(x => x.ZipCode)
            .HasFilter("[ZipCode] IS NOT NULL");
    }
}
