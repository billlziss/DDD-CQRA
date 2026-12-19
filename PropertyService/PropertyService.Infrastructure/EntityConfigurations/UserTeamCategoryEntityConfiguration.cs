using PropertyService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PropertyService.Infrastructure.EntityConfigurations;

public class UserTeamCategoryEntityConfiguration : IEntityTypeConfiguration<UserTeamCategory>
{
    public void Configure(EntityTypeBuilder<UserTeamCategory> builder)
    {
        builder.ToTable("UserTeamCategories");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.UserId);
        builder.Property(e => e.TeamCategoryId);

        builder.HasOne(e => e.TeamSubCategory)
            .WithMany()
            .HasForeignKey(e => e.TeamCategoryId);
    }
}

