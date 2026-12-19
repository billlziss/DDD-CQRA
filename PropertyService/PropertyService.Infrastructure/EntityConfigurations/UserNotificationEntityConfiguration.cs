using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the UserNotification entity.
/// Maps to existing UserNotifications table in datum_api database.
/// </summary>
public class UserNotificationEntityConfiguration : IEntityTypeConfiguration<UserNotification>
{
    public void Configure(EntityTypeBuilder<UserNotification> builder)
    {
        builder.ToTable("UserNotifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.UserId)
            .HasColumnName("UserId")
            .IsRequired();

        builder.Property(x => x.IsRead)
            .HasColumnName("IsRead")
            .IsRequired();

        builder.Property(x => x.EntityStatusId)
            .HasColumnName("EntityStatusId");

        builder.Property(x => x.TypeId)
            .HasColumnName("TypeId");

        builder.Property(x => x.PropertyId)
            .HasColumnName("PropertyId");

        builder.Property(x => x.RelatedUserId)
            .HasColumnName("RelatedUserId");

        builder.Property(x => x.ConfigurationId)
            .HasColumnName("ConfigurationId");

        builder.Property(x => x.AdditionalData)
            .HasColumnName("AdditionalData");

        builder.Property(x => x.LastModifiedAt)
            .HasColumnName("LastModifiedAt");

        builder.Property(x => x.HostedConfigurationId)
            .HasColumnName("HostedConfigurationId");

        builder.Property(x => x.CreatedDate)
            .HasColumnName("CreatedDate");

        builder.Property(x => x.InsightId)
            .HasColumnName("InsightId");

        builder.Property(x => x.DDRequestedId)
            .HasColumnName("DDRequestedId");

        builder.Property(x => x.InsightPageId)
            .HasColumnName("InsightPageId");

        builder.Property(x => x.ListingPageId)
            .HasColumnName("ListingPageId");

        builder.Property(x => x.NoteMentionedId)
            .HasColumnName("NoteMentionedId");

        builder.Property(x => x.OMRequestedId)
            .HasColumnName("OMRequestedId");

        builder.Property(x => x.PrivacyPageRequestedId)
            .HasColumnName("PrivacyPageRequestedId");

        // Indexes for performance
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.ConfigurationId)
            .HasFilter("[ConfigurationId] IS NOT NULL");
        builder.HasIndex(x => x.TypeId)
            .HasFilter("[TypeId] IS NOT NULL");
    }
}
