using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the ListingPageAccess entity.
/// Maps to existing ListingPageAccess table in datum_api database.
/// </summary>
public class ListingPageAccessEntityConfiguration : IEntityTypeConfiguration<ListingPageAccess>
{
    public void Configure(EntityTypeBuilder<ListingPageAccess> builder)
    {
        builder.ToTable("ListingPageAccess");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.IndustryRoleId)
            .HasColumnName("IndustryRoleId");

        builder.Property(x => x.UserId)
            .HasColumnName("UserId");

        builder.Property(x => x.Email)
            .HasColumnName("Email")
            .HasMaxLength(255);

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
        builder.HasIndex(x => new { x.IndustryRoleId, x.ConfigurationId })
            .HasFilter("[IndustryRoleId] IS NOT NULL");
        builder.HasIndex(x => new { x.UserId, x.ConfigurationId })
            .HasFilter("[UserId] IS NOT NULL");
        builder.HasIndex(x => x.ConfigurationId)
            .HasFilter("[ConfigurationId] IS NOT NULL");
    }
}
