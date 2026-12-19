using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightsMappingEntityConfiguration : IEntityTypeConfiguration<InsightsMapping>
{
    public void Configure(EntityTypeBuilder<InsightsMapping> builder)
    {
        builder.ToTable("InsightsMapping");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.InsightId);
        builder.Property(e => e.ConfigurationId);
        // StageStatusId column doesn't exist in database - ignore it
        builder.Ignore(e => e.StageStatusId);
        builder.Property(e => e.SaveStatusId);
        builder.Property(e => e.IsFeatured);
        builder.Property(e => e.DisplayOrder);
        builder.Property(e => e.ModifiedByHost);
        builder.Property(e => e.CreatedBy);
        builder.Property(e => e.CreatedDate);
        builder.Property(e => e.UpdatedBy);
        builder.Property(e => e.UpdatedDate);
        builder.Property(e => e.LastModifiedAt);

    }
}
