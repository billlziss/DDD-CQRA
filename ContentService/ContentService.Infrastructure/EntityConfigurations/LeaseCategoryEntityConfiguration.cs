using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class LeaseCategoryEntityConfiguration : IEntityTypeConfiguration<LeaseCategory>
{
    public void Configure(EntityTypeBuilder<LeaseCategory> builder)
    {
        builder.ToTable("LeaseCategory");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(100);
        builder.Ignore(x => x.Active); // LeaseCategory table doesn't have Active column
    }
}
