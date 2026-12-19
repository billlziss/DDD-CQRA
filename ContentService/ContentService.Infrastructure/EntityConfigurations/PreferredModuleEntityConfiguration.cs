using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class PreferredModuleEntityConfiguration : IEntityTypeConfiguration<PreferredModule>
{
    public void Configure(EntityTypeBuilder<PreferredModule> builder)
    {
        builder.ToTable("PreferredModules");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(255);
        builder.Property(x => x.Status).HasColumnName("Status");
    }
}
