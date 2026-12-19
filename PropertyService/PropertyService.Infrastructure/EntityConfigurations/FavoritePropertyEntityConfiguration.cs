using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the FavoriteProperty entity.
/// Maps to existing FavoriteProperty table in datum_api database.
/// </summary>
public class FavoritePropertyEntityConfiguration : IEntityTypeConfiguration<FavoriteProperty>
{
    public void Configure(EntityTypeBuilder<FavoriteProperty> builder)
    {
        builder.ToTable("FavoriteProperty");

        // Configure FavoritePropertyId as primary key with value object conversion
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? FavoritePropertyId.Create() : FavoritePropertyId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        // CRITICAL: Tell EF Core to NEVER include Id in INSERT statements
        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        // Core Properties
        builder.Property(x => x.PropertyId)
            .IsRequired();

        builder.Property(x => x.AdminId)
            .IsRequired();

        builder.Property(x => x.Favorite)
            .IsRequired();

        builder.Property(x => x.ConfigurationId);

        // Audit - map to existing column names
        builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedDate");
        builder.Property(x => x.UpdatedAt)
            .HasColumnName("ModifiedDate");

        // Indexes for performance
        builder.HasIndex(x => new { x.AdminId, x.PropertyId })
            .IsUnique();
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => x.ConfigurationId)
            .HasFilter("[ConfigurationId] IS NOT NULL");
    }
}
