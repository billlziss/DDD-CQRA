using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class PropertyConditionEntityConfiguration : IEntityTypeConfiguration<PropertyCondition>
{
    public void Configure(EntityTypeBuilder<PropertyCondition> builder)
    {
        builder.ToTable("PropertyConditions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(50); // PropertyConditions table uses Description, not Name
        builder.Property(x => x.Active).HasColumnName("Active");
        builder.Ignore(x => x.Name); // Computed property
    }
}
