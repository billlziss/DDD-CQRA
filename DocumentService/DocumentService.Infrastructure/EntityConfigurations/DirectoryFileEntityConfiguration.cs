using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the DirectoryFile entity.
/// Maps to DatumDirectoryFile table.
/// </summary>
public class DirectoryFileEntityConfiguration : IEntityTypeConfiguration<DirectoryFile>
{
    public void Configure(EntityTypeBuilder<DirectoryFile> builder)
    {
        builder.ToTable("DatumDirectoryFile");

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? DirectoryFileId.Create() : DirectoryFileId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.DirectoryId)
            .HasConversion(
                id => id.Value,
                value => DirectoryId.From(value))
            .HasColumnName("DirectoryId")
            .IsRequired();

        builder.Property(x => x.PropertyId).IsRequired();
        builder.Property(x => x.FileName).HasMaxLength(500).IsRequired();
        builder.Property(x => x.OriginalFileName).HasMaxLength(500);
        builder.Property(x => x.BlobPath).HasMaxLength(1000);
        builder.Property(x => x.ContentType).HasMaxLength(100);
        builder.Property(x => x.FileSize);
        builder.Property(x => x.SortOrder).HasDefaultValue(0);
        builder.Property(x => x.EntityStatusId).HasDefaultValue(1);
        builder.Property(x => x.ConfigurationId);

        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.CreatedAt).HasColumnName("CreatedDate");
        builder.Property(x => x.UpdatedAt).HasColumnName("ModifiedDate");

        builder.HasIndex(x => x.DirectoryId);
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => new { x.PropertyId, x.EntityStatusId });
    }
}
