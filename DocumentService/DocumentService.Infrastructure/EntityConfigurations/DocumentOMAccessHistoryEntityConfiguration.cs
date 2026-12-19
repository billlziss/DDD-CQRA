using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the DocumentOMAccessHistory entity.
/// Maps to DocumentVaultOMAccessHistory table.
/// </summary>
public class DocumentOMAccessHistoryEntityConfiguration : IEntityTypeConfiguration<DocumentOMAccessHistory>
{
    public void Configure(EntityTypeBuilder<DocumentOMAccessHistory> builder)
    {
        builder.ToTable("DocumentVaultOMAccessHistory");

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? DocumentOMAccessHistoryId.Create() : DocumentOMAccessHistoryId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.DocumentOMAccessId)
            .HasConversion(
                id => id.Value,
                value => DocumentOMAccessId.From(value))
            .HasColumnName("DocumentVaultOMAccessId")
            .IsRequired();

        builder.Property(x => x.PreviousStatus).HasConversion<int>();
        builder.Property(x => x.NewStatus).HasConversion<int>();
        builder.Property(x => x.ChangedBy);
        builder.Property(x => x.ChangedAt).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(1000);

        builder.HasIndex(x => x.DocumentOMAccessId);
        builder.HasIndex(x => x.ChangedAt);
    }
}
