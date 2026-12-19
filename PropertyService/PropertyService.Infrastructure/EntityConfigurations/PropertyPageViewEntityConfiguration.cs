using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the PropertyPageView entity.
/// Maps to existing OeplPropertyTracker table in datum_api database.
/// </summary>
public class PropertyPageViewEntityConfiguration : IEntityTypeConfiguration<PropertyPageView>
{
    public void Configure(EntityTypeBuilder<PropertyPageView> builder)
    {
        builder.ToTable("OeplPropertyTracker");

        // Configure PropertyPageViewId as primary key with value object conversion
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? PropertyPageViewId.Create() : PropertyPageViewId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        // CRITICAL: Tell EF Core to NEVER include Id in INSERT statements
        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        // Core Properties
        builder.Property(x => x.PropertyId)
            .IsRequired();

        builder.Property(x => x.UserId);

        builder.Property(x => x.UserIpAddress)
            .HasColumnName("IpAddress")
            .HasMaxLength(50);

        builder.Property(x => x.DeviceType)
            .HasColumnName("Device")
            .IsRequired();

        builder.Property(x => x.ConfigurationId);

        // Audit
        builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedDate")
            .IsRequired();
        builder.Property(x => x.UpdatedAt)
            .HasColumnName("ModifiedDate");

        // Indexes for performance
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => x.UserId)
            .HasFilter("[UserId] IS NOT NULL");
        builder.HasIndex(x => x.ConfigurationId)
            .HasFilter("[ConfigurationId] IS NOT NULL");
    }
}
