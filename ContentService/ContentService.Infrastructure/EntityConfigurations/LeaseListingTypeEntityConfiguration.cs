using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class LeaseListingTypeEntityConfiguration : IEntityTypeConfiguration<LeaseListingType>
{
    public void Configure(EntityTypeBuilder<LeaseListingType> builder)
    {
        builder.ToTable("LeaseListingType");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description"); // LeaseListingType table uses Description, not Name
        builder.Property(x => x.Active).HasColumnName("Active");
        builder.Ignore(x => x.Name); // Computed property
    }
}
