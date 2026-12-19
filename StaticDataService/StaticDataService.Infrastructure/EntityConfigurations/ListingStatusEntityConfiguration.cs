using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class ListingStatusEntityConfiguration : IEntityTypeConfiguration<ListingStatus>
{
    public void Configure(EntityTypeBuilder<ListingStatus> builder)
    {
        builder.ToTable("PropertyStatus");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(100);
        builder.Property(x => x.IsActive).HasColumnName("IsActive"); 
        builder.Ignore(x => x.Name);
    }
}
