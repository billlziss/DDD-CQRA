using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class AcquisitionCriteriaSubTypeEntityConfiguration : IEntityTypeConfiguration<AcquisitionCriteriaSubType>
{
    public void Configure(EntityTypeBuilder<AcquisitionCriteriaSubType> builder)
    {
        builder.ToTable("AcquisitionCriteriaSubType");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(255);
        builder.Property(x => x.AcquisitionTypeId).HasColumnName("AcquisitionTypeId");
        builder.Property(x => x.Status).HasColumnName("Status");

        builder.HasIndex(x => x.AcquisitionTypeId);
    }
}
