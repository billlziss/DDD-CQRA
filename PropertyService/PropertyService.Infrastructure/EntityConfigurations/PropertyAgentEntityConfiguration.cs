using PropertyService.Domain.Entities;
using PropertyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the PropertyAgent entity.
/// Maps to existing PropertyAgents table in datum_api database.
/// </summary>
public class PropertyAgentEntityConfiguration : IEntityTypeConfiguration<PropertyAgent>
{
    public void Configure(EntityTypeBuilder<PropertyAgent> builder)
    {
        builder.ToTable("PropertyAgents");

        // Configure PropertyAgentId as primary key with value object conversion
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? PropertyAgentId.Create() : PropertyAgentId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        // CRITICAL: Tell EF Core to NEVER include Id in INSERT statements
        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        // Foreign key to Property with value object conversion
        builder.Property(x => x.PropertyId)
            .HasConversion(
                id => id.Value,
                value => PropertyId.From(value))
            .HasColumnName("PropertyId")
            .IsRequired();

        builder.Property(x => x.AgentId)
            .IsRequired();

        builder.Property(x => x.SortOrder)
            .HasDefaultValue((short)0);

        builder.Property(x => x.EntityStatusId)
            .IsRequired()
            .HasDefaultValue(1);

        // Notification settings
        builder.Property(x => x.IsNotificationEnabled)
            .HasDefaultValue(false);

        builder.Property(x => x.IsCANotificationEnabled)
            .HasDefaultValue(false);

        // Access settings
        builder.Property(x => x.IsAdditionalAgent)
            .HasDefaultValue(false);

        builder.Property(x => x.HasListingPageAccess)
            .HasColumnName("ListingPageAccess")
            .HasDefaultValue(true);

        // Audit - map to existing column names
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedDate");
        builder.Property(x => x.UpdatedAt)
            .HasColumnName("ModifiedDate");

        // Indexes for performance
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => x.AgentId);
        builder.HasIndex(x => new { x.PropertyId, x.EntityStatusId });
    }
}
