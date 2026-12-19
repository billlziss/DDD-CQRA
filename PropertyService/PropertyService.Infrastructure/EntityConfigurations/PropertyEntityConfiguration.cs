using PropertyService.Domain.Entities;
using PropertyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the Property entity.
/// Maps to existing Property table in datum_api database.
/// </summary>
public class PropertyEntityConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("Property");

        // Configure PropertyId as primary key with value object conversion
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? PropertyId.Create() : PropertyId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        // CRITICAL: Tell EF Core to NEVER include Id in INSERT statements
        // This is required because value object conversions interfere with EF Core's
        // default "is this the default value" detection for IDENTITY columns
        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        // Core Properties
        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .HasColumnType("varchar(200)")
            .IsRequired();

        builder.Property(x => x.Title)
            .HasMaxLength(500);

        builder.Property(x => x.MetaDescription)
            .HasMaxLength(500);

        builder.Property(x => x.PropertyContent)
            .HasColumnType("text");

        builder.Property(x => x.CDDescription)
            .HasColumnType("text");

        // Images
        builder.Property(x => x.FeaturedImage)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(x => x.BannerImage)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(x => x.FeaturedImageAltText)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(x => x.BannerImageAltText)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        // URLs and Slugs
        builder.Property(x => x.URLSlug)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(x => x.PrivateURL)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(x => x.PrivateURLSlug)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(x => x.HashId)
            .HasMaxLength(255);

        // Status and Visibility
        builder.Property(x => x.PropertyStatusId);
        builder.Property(x => x.StatusDate)
            .IsRequired();
        builder.Property(x => x.EntityStatusId)
            .IsRequired();
        builder.Property(x => x.SaveStatusId)
            .IsRequired();
        builder.Property(x => x.FeaturedHome)
            .IsRequired();
        builder.Property(x => x.PrivateList)
            .IsRequired();
        builder.Property(x => x.DisplayOrder)
            .IsRequired();
        builder.Property(x => x.FeaturedCloseDeal)
            .IsRequired();
        builder.Property(x => x.FeaturedCloseDealOrder)
            .IsRequired();

        // Additional Properties
        builder.Property(x => x.Occupancy)
            .IsRequired();
        builder.Property(x => x.APN)
            .HasMaxLength(200)
            .HasColumnType("varchar(200)");
        builder.Property(x => x.MainVideo)
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");
        builder.Property(x => x.ReportDate);

        // Configuration and Multi-tenancy
        builder.Property(x => x.ConfigurationId);

        // Collaboration
        builder.Property(x => x.IsCollab);
        builder.Property(x => x.CollabStatus)
            .IsRequired();

        // Video Settings
        builder.Property(x => x.ShowVideoInPageBanner)
            .IsRequired();
        builder.Property(x => x.ShowVideoInPhotoReel)
            .IsRequired();

        // Image Rights
        builder.Property(x => x.IsImageRight)
            .IsRequired();
        builder.Property(x => x.ImageRightDate)
            .IsRequired();
        builder.Property(x => x.ImageRightBy)
            .IsRequired();

        // Type References
        builder.Property(x => x.EncumbranceTypeId)
            .IsRequired();
        builder.Property(x => x.HotelAssetTypeId)
            .IsRequired();
        builder.Property(x => x.HotelClassificationTypeId)
            .IsRequired();
        builder.Property(x => x.LaborTypeId)
            .IsRequired();
        builder.Property(x => x.OwnershipInterestTypeId)
            .IsRequired();
        builder.Property(x => x.LeaseCategoryId);

        // Flags
        builder.Property(x => x.IsMigrated);
        builder.Property(x => x.IsDocumentVaultNotificationEnabled);
        builder.Property(x => x.IsCustomWebsite);

        // Audit
        builder.Property(x => x.CreatedBy)
            .IsRequired();
        builder.Property(x => x.UpdatedBy);

        // IAuditable implementation
        builder.Property(x => x.CreatedAt)
            .HasColumnName("CreatedDate")
            .IsRequired();
        builder.Property(x => x.UpdatedAt)
            .HasColumnName("ModifiedDate");

        // Legacy properties (mapped to same columns)
        builder.Ignore(x => x.CreatedDate);
        builder.Ignore(x => x.ModifiedDate);

        // Domain events are not persisted
        builder.Ignore(x => x.DomainEvents);

        // Indexes
        builder.HasIndex(x => x.HashId)
            .HasFilter("[HashId] IS NOT NULL");
        builder.HasIndex(x => x.URLSlug)
            .HasFilter("[URLSlug] IS NOT NULL");
        builder.HasIndex(x => x.ConfigurationId)
            .HasFilter("[ConfigurationId] IS NOT NULL");
        builder.HasIndex(x => x.PropertyStatusId)
            .HasFilter("[PropertyStatusId] IS NOT NULL");
    }
}

