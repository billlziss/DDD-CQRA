using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the DocumentDirectory entity.
/// Maps to DatumDirectory table.
/// </summary>
public class DirectoryEntityConfiguration : IEntityTypeConfiguration<DocumentDirectory>
{
    public void Configure(EntityTypeBuilder<DocumentDirectory> builder)
    {
        builder.ToTable("DatumDirectory");

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? DirectoryId.Create() : DirectoryId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.PropertyId).IsRequired();
        builder.Property(x => x.ParentId);
        builder.Property(x => x.Name).HasMaxLength(500).IsRequired();
        builder.Property(x => x.BlobContainer).HasMaxLength(500);
        builder.Property(x => x.BlobPath).HasMaxLength(1000);
        builder.Property(x => x.SortOrder).HasDefaultValue(0);
        builder.Property(x => x.EntityStatusId).HasDefaultValue(1);
        builder.Property(x => x.ConfigurationId);

        builder.Property(x => x.AccessLevel)
            .HasConversion<int>()
            .HasColumnName("AccessLevel")
            .HasDefaultValue(DocumentAccessLevel.Public);

        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.CreatedAt).HasColumnName("CreatedDate");
        builder.Property(x => x.UpdatedAt).HasColumnName("ModifiedDate");

        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => x.ParentId);
        builder.HasIndex(x => new { x.PropertyId, x.EntityStatusId });
    }
}
