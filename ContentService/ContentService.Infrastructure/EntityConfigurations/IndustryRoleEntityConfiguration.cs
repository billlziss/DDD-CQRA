using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the IndustryRole entity.
/// </summary>
public class IndustryRoleEntityConfiguration : IEntityTypeConfiguration<IndustryRole>
{
    public void Configure(EntityTypeBuilder<IndustryRole> builder)
    {
        builder.ToTable("IndustryRole"); // Matches datum_api table name (singular)

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.Role)
            .HasColumnName("Role")
            .HasMaxLength(100);

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("DisplayOrder");

        builder.Property(x => x.Active)
            .HasColumnName("Active");
    }
}
