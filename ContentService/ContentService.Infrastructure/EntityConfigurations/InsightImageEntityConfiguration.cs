using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightImageEntityConfiguration : IEntityTypeConfiguration<InsightImage>
{
    public void Configure(EntityTypeBuilder<InsightImage> builder)
    {
        builder.ToTable("InsightImages");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.InsightId);
        builder.Property(e => e.ImageId);
        builder.Property(e => e.UserId);
        builder.Property(e => e.IsProcess);
        builder.Property(e => e.IsDelete);
        builder.Property(e => e.CreatedDate);
        builder.Property(e => e.UniqueId).HasMaxLength(255);
        builder.Property(e => e.Filename).HasMaxLength(500);
        builder.Property(e => e.IsSaveFTP);
        builder.Property(e => e.ImageMode);
        builder.Property(e => e.Thumbnail).HasMaxLength(500);
        builder.Property(e => e.ImageOrder);
        builder.Property(e => e.IsUploaded);
        builder.Property(e => e.LastModifiedAt);
        builder.Property(e => e.FilePath).HasMaxLength(1000);
        builder.Property(e => e.PageCount);
    }
}
