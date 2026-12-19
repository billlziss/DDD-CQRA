using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class IndustryRoleEntityConfiguration : IEntityTypeConfiguration<IndustryRole>
{
    public void Configure(EntityTypeBuilder<IndustryRole> builder)
    {
        builder.ToTable("IndustryRole"); 
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.Role).HasColumnName("Role").HasMaxLength(100);
        builder.Property(x => x.DisplayOrder).HasColumnName("DisplayOrder");
        builder.Property(x => x.Active).HasColumnName("Active");
    }
}
