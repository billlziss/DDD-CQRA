using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

public class TeamSubCategoryEntityConfiguration : IEntityTypeConfiguration<TeamSubCategory>
{
    public void Configure(EntityTypeBuilder<TeamSubCategory> builder)
    {
        builder.ToTable("TeamSubCategory");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.Name).HasMaxLength(256);
        builder.Property(e => e.ConfigurationId);
        builder.Property(e => e.IsDeleted);
    }
}

