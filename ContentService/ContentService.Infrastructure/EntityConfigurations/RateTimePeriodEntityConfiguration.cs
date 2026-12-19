using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class RateTimePeriodEntityConfiguration : IEntityTypeConfiguration<RateTimePeriod>
{
    public void Configure(EntityTypeBuilder<RateTimePeriod> builder)
    {
        builder.ToTable("RateTimePeriod");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(50); // RateTimePeriod table uses Description, not Name
        builder.Property(x => x.SortOrder).HasColumnName("SortOrder"); // RateTimePeriod table uses SortOrder, not DisplayOrder
        builder.Property(x => x.Active).HasColumnName("Active");
        builder.Ignore(x => x.Name); // Computed property
        builder.Ignore(x => x.DisplayOrder); // Computed property
    }
}
