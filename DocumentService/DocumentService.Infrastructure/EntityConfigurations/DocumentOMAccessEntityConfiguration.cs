using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the DocumentOMAccess entity.
/// Maps to DocumentVaultOMAccess table.
/// </summary>
public class DocumentOMAccessEntityConfiguration : IEntityTypeConfiguration<DocumentOMAccess>
{
    public void Configure(EntityTypeBuilder<DocumentOMAccess> builder)
    {
        builder.ToTable("DocumentVaultOMAccess");

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? DocumentOMAccessId.Create() : DocumentOMAccessId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.DirectoryId)
            .HasConversion(
                id => id.Value,
                value => DirectoryId.From(value))
            .HasColumnName("DatumDirectoryId")
            .IsRequired();

        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.UserEmail).HasMaxLength(255);
        builder.Property(x => x.Access).HasConversion<int>().HasDefaultValue(AccessRequestStatus.None);
        builder.Property(x => x.IndustryRoleId);
        builder.Property(x => x.ConfigurationId);

        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.CreatedAt).HasColumnName("CreatedDate");
        builder.Property(x => x.UpdatedAt).HasColumnName("ModifiedDate");

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.DirectoryId);
        builder.HasIndex(x => new { x.UserId, x.DirectoryId }).IsUnique();
        builder.HasIndex(x => x.Access);
    }
}
