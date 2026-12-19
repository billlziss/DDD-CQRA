using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class RateTimePeriodEntityConfiguration : IEntityTypeConfiguration<RateTimePeriod>
{
    public void Configure(EntityTypeBuilder<RateTimePeriod> builder)
    {
        builder.ToTable("RateTimePeriod");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(50); 
        builder.Property(x => x.SortOrder).HasColumnName("SortOrder"); 
        builder.Property(x => x.Active).HasColumnName("Active");
        builder.Ignore(x => x.Name); 
        builder.Ignore(x => x.DisplayOrder);
    }
}
