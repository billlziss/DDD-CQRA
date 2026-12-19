using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightElementTypeEntityConfiguration : IEntityTypeConfiguration<InsightElementType>
{
    public void Configure(EntityTypeBuilder<InsightElementType> builder)
    {
        builder.ToTable("InsightElementTypes");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.Name).HasMaxLength(255);
    }
}
