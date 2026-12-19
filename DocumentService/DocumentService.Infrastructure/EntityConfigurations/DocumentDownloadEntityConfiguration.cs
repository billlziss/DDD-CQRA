using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the DocumentDownload entity.
/// Maps to DocumentVault table.
/// </summary>
public class DocumentDownloadEntityConfiguration : IEntityTypeConfiguration<DocumentDownload>
{
    public void Configure(EntityTypeBuilder<DocumentDownload> builder)
    {
        builder.ToTable("DocumentVault");

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? DocumentDownloadId.Create() : DocumentDownloadId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.PropertyId).IsRequired();
        builder.Property(x => x.UserId).IsRequired();

        builder.Property(x => x.DirectoryFileId)
            .HasConversion(
                id => id == null ? (int?)null : id.Value,
                value => value.HasValue ? DirectoryFileId.From(value.Value) : null)
            .HasColumnName("DirectoryFileId");

        builder.Property(x => x.FilePath).HasMaxLength(1000);
        builder.Property(x => x.DocumentType).HasMaxLength(50).IsRequired();
        builder.Property(x => x.DownloadDateTime).IsRequired();
        builder.Property(x => x.ConfigurationId);
        builder.Property(x => x.HostedConfigurationId);
        builder.Property(x => x.UserIpAddress).HasMaxLength(50);
        builder.Property(x => x.DeviceType).HasConversion<int>().HasDefaultValue(DeviceType.Desktop);

        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => new { x.UserId, x.PropertyId });
        builder.HasIndex(x => x.DownloadDateTime);
    }
}
