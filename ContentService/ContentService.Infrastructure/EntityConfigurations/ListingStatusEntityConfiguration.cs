using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class ListingStatusEntityConfiguration : IEntityTypeConfiguration<ListingStatus>
{
    public void Configure(EntityTypeBuilder<ListingStatus> builder)
    {
        builder.ToTable("PropertyStatus");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(100);
        builder.Property(x => x.IsActive).HasColumnName("IsActive"); // PropertyStatus table uses IsActive, not Active
        builder.Ignore(x => x.Name); // Computed property
    }
}
