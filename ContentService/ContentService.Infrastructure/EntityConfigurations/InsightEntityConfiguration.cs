using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightEntityConfiguration : IEntityTypeConfiguration<Insight>
{
    public void Configure(EntityTypeBuilder<Insight> builder)
    {
        builder.ToTable("WPPosts");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.PostAuthor);
        builder.Property(e => e.PostDate);
        builder.Property(e => e.PostTitle);
        builder.Property(e => e.PostExcerpt);
        builder.Property(e => e.PostStatus).HasMaxLength(50);
        builder.Property(e => e.CommentStatus);
        builder.Property(e => e.PostModified);
        builder.Property(e => e.PostContentFiltered);
        builder.Property(e => e.Guid).HasMaxLength(500);
        builder.Property(e => e.CommentCount);
        builder.Property(e => e.Authors).HasMaxLength(500);
        builder.Property(e => e.FeaturedInsight);
        builder.Property(e => e.Category).HasMaxLength(255);
        builder.Property(e => e.PostTags);
        builder.Property(e => e.DocumentPermission);
        builder.Property(e => e.PublishedDate);
        builder.Property(e => e.KeyPhrase).HasMaxLength(500);
        builder.Property(e => e.MetaDescription).HasMaxLength(1000);
        builder.Property(e => e.DisplayOrder);
        builder.Property(e => e.InsightVideoLink).HasMaxLength(1000);
        builder.Property(e => e.IsDeleted);
        builder.Property(e => e.DeletedDate);
        builder.Property(e => e.LastModifiedAt);
        builder.Property(e => e.PostDateGMT);
        builder.Property(e => e.PostModifiedGMT);
        builder.Property(e => e.PostVisibility);
        builder.Property(e => e.ConfigurationId);
        builder.Property(e => e.InsightElements);
        builder.Property(e => e.HasImageRights);
        builder.Property(e => e.PrivateListingUrl).HasMaxLength(500);
        builder.Property(e => e.BlobStorageUrl).HasMaxLength(1000);
        builder.Property(e => e.UrlSlug).HasMaxLength(500);
        builder.Property(e => e.HashId);
        builder.Property(e => e.SaveStatusId);

        builder.HasMany(e => e.Images)
            .WithOne(i => i.Insight)
            .HasForeignKey(i => i.InsightId);

        builder.HasMany(e => e.Elements)
            .WithOne(e => e.Insight)
            .HasForeignKey(e => e.InsightId);

        builder.HasMany(e => e.Tags)
            .WithOne(t => t.Insight)
            .HasForeignKey(t => t.InsightId);

        builder.HasMany(e => e.Mappings)
            .WithOne(m => m.Insight)
            .HasForeignKey(m => m.InsightId);
    }
}
