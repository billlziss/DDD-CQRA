using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class BuildingClassEntityConfiguration : IEntityTypeConfiguration<BuildingClass>
{
    public void Configure(EntityTypeBuilder<BuildingClass> builder)
    {
        builder.ToTable("BuildingClass");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(100);
        builder.Ignore(x => x.Active); // BuildingClass table doesn't have Active column
        builder.Ignore(x => x.Name); // Computed property
    }
}
