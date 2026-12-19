using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the DocumentVaultListingPageAccess entity.
/// </summary>
public class DocumentVaultListingPageAccessEntityConfiguration : IEntityTypeConfiguration<DocumentVaultListingPageAccess>
{
    public void Configure(EntityTypeBuilder<DocumentVaultListingPageAccess> builder)
    {
        builder.ToTable("DocumentVaultListingPageAccess");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.IndustryRoleId)
            .HasColumnName("IndustryRoleId");

        builder.Property(x => x.UserId)
            .HasColumnName("UserId");

        builder.Property(x => x.UserEmail)
            .HasColumnName("UserEmail")
            .HasMaxLength(255);

        builder.Property(x => x.PropertyId)
            .HasColumnName("PropertyId");

        builder.Property(x => x.Access)
            .HasColumnName("Access");

        builder.Property(x => x.HasDefaultAccess)
            .HasColumnName("HasDefaultAccess");

        builder.Property(x => x.ConfigurationId)
            .HasColumnName("ConfigurationId");

        builder.Property(x => x.ApprovedBy)
            .HasColumnName("ApprovedBy");

        builder.Property(x => x.ApprovedDate)
            .HasColumnName("ApprovedDate");

        builder.Property(x => x.RejectedBy)
            .HasColumnName("RejectedBy");

        builder.Property(x => x.RejectedDate)
            .HasColumnName("RejectedDate");

        builder.Property(x => x.CreatedBy)
            .HasColumnName("CreatedBy");

        builder.Property(x => x.CreatedDate)
            .HasColumnName("CreatedDate");

        builder.Property(x => x.UpdatedBy)
            .HasColumnName("UpdatedBy");

        builder.Property(x => x.UpdatedDate)
            .HasColumnName("UpdatedDate");

        builder.Property(x => x.LastModifiedAt)
            .HasColumnName("LastModifiedAt");

        // Indexes for performance
        builder.HasIndex(x => new { x.IndustryRoleId, x.PropertyId })
            .HasFilter("[IndustryRoleId] IS NOT NULL");
        builder.HasIndex(x => new { x.UserId, x.PropertyId })
            .HasFilter("[UserId] IS NOT NULL");
        builder.HasIndex(x => x.PropertyId)
            .HasFilter("[PropertyId] IS NOT NULL");
    }
}
