using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class AcquisitionCriteriaTypeEntityConfiguration : IEntityTypeConfiguration<AcquisitionCriteriaType>
{
    public void Configure(EntityTypeBuilder<AcquisitionCriteriaType> builder)
    {
        builder.ToTable("AcquisitionCriteriaType");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(255);
        builder.Property(x => x.ModuleId).HasColumnName("ModuleId");
        builder.Property(x => x.RegionId).HasColumnName("RegionId");
        builder.Property(x => x.Status).HasColumnName("Status");

        builder.HasIndex(x => x.ModuleId);
        builder.HasIndex(x => x.RegionId);

        // Configure one-to-many relationship with SubTypes
        builder.HasMany(x => x.SubTypes)
            .WithOne(x => x.AcquisitionType)
            .HasForeignKey(x => x.AcquisitionTypeId);
    }
}
