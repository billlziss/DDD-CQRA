using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class BuildingClassEntityConfiguration : IEntityTypeConfiguration<BuildingClass>
{
    public void Configure(EntityTypeBuilder<BuildingClass> builder)
    {
        builder.ToTable("BuildingClass");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(100);
        builder.Ignore(x => x.Active); 
        builder.Ignore(x => x.Name);
    }
}
