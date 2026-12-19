using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightTagEntityConfiguration : IEntityTypeConfiguration<InsightTag>
{
    public void Configure(EntityTypeBuilder<InsightTag> builder)
    {
        builder.ToTable("InsightTags");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.InsightId);
        builder.Property(e => e.TagName).HasMaxLength(255);
        builder.Property(e => e.IsSelected);
        builder.Property(e => e.IsDeleted);
        builder.Property(e => e.LastModifiedAt);
    }
}
