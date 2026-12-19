using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightElementEntityConfiguration : IEntityTypeConfiguration<InsightElement>
{
    public void Configure(EntityTypeBuilder<InsightElement> builder)
    {
        builder.ToTable("InsightElements");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.InsightId);
        builder.Property(e => e.InsightElementTypeId);
        builder.Property(e => e.ElementOrder);
        builder.Property(e => e.Content);
        builder.Property(e => e.LastModifiedAt);

        builder.HasOne(e => e.ElementType)
            .WithMany()
            .HasForeignKey(e => e.InsightElementTypeId);
    }
}
