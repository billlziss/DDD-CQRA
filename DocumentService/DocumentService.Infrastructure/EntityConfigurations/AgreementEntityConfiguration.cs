using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the Agreement entity.
/// Maps to NDATracker table.
/// </summary>
public class AgreementEntityConfiguration : IEntityTypeConfiguration<Agreement>
{
    public void Configure(EntityTypeBuilder<Agreement> builder)
    {
        builder.ToTable("NDATracker");

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? AgreementId.Create() : AgreementId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.PropertyId).IsRequired();
        builder.Property(x => x.IpAddress).HasColumnName("IPAddress").HasMaxLength(50);
        builder.Property(x => x.CreatedDateTime).IsRequired();
        builder.Property(x => x.NdaSigned).HasColumnName("NDASigned");
        builder.Property(x => x.DocId).HasMaxLength(100);
        builder.Property(x => x.PdfFile).HasColumnName("PDFFile").HasMaxLength(500);
        builder.Property(x => x.EmailTo).HasMaxLength(255);
        builder.Property(x => x.ConfigurationId);
        builder.Property(x => x.HostedConfigurationId);

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => new { x.UserId, x.PropertyId });
        builder.HasIndex(x => x.DocId);
    }
}
