using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

public class PropertyHighlightsEntityConfiguration : IEntityTypeConfiguration<PropertyHighlights>
{
    public void Configure(EntityTypeBuilder<PropertyHighlights> builder)
    {
        builder.ToTable("PropertyHighlights");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.PropertyId).HasColumnName("PropertyId");
        builder.Property(e => e.EntityStatusId).HasColumnName("EntityStatusId");
        builder.Property(e => e.Icon).HasColumnName("Icon").HasMaxLength(50);
        builder.Property(e => e.Field).HasColumnName("Field").HasMaxLength(100);
        builder.Property(e => e.DisplayLabel).HasColumnName("DisplayLabel").HasMaxLength(200);
        builder.Property(e => e.SortingOrder).HasColumnName("SortingOrder");
        builder.Property(e => e.LastModifiedAt).HasColumnName("LastModifiedAt");

        // Performance: Add indexes for frequently queried fields
        builder.HasIndex(e => e.PropertyId); // Index for property lookups
        builder.HasIndex(e => new { e.PropertyId, e.EntityStatusId }); // Composite index for filtered queries
        builder.HasIndex(e => new { e.PropertyId, e.SortingOrder }); // Composite index for ordered queries
    }
}


