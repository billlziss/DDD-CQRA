using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class FeaturedInsightEntityConfiguration : IEntityTypeConfiguration<FeaturedInsight>
{
    public void Configure(EntityTypeBuilder<FeaturedInsight> builder)
    {
        builder.ToTable("FeaturedInsights");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.InsightId);
        builder.Property(e => e.ConfigurationId);
        builder.Property(e => e.DisplayOrder);
        builder.Property(e => e.CreatedDate);
        builder.Property(e => e.LastModifiedAt);

        builder.HasOne(e => e.Insight)
            .WithMany()
            .HasForeignKey(e => e.InsightId);
    }
}
