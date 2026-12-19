using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the SpaceNeeds entity.
/// </summary>
public class SpaceNeedsEntityConfiguration : IEntityTypeConfiguration<SpaceNeeds>
{
    public void Configure(EntityTypeBuilder<SpaceNeeds> builder)
    {
        builder.ToTable("SpaceNeeds");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.Name)
            .HasColumnName("Name")
            .HasMaxLength(100);

        builder.Property(x => x.Order)
            .HasColumnName("order");

        builder.Property(x => x.Active)
            .HasColumnName("Active");
    }
}
