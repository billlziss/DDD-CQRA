using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class LeaseListingTypeEntityConfiguration : IEntityTypeConfiguration<LeaseListingType>
{
    public void Configure(EntityTypeBuilder<LeaseListingType> builder)
    {
        builder.ToTable("LeaseListingType");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description"); 
        builder.Property(x => x.Active).HasColumnName("Active");
        builder.Ignore(x => x.Name); 
    }
}
