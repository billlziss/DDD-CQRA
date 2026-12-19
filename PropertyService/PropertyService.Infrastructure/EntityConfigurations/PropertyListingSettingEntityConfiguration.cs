using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the PropertyListingSetting entity.
/// </summary>
public class PropertyListingSettingEntityConfiguration : IEntityTypeConfiguration<PropertyListingSetting>
{
    public void Configure(EntityTypeBuilder<PropertyListingSetting> builder)
    {
        builder.ToTable("PropertyListingSetting");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.PropertyId)
            .HasColumnName("PropertyId");

        builder.Property(x => x.PrivacyLevelId)
            .HasColumnName("PrivacyLevelId");

        builder.Property(x => x.LastModifiedAt)
            .HasColumnName("LastModifiedAt");

        builder.HasIndex(x => x.PropertyId);
    }
}
