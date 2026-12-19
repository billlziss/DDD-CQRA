using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class CompanyEntityConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CompanyName).HasColumnName("CompanyName").HasMaxLength(255);
        builder.Property(x => x.IsDelete).HasColumnName("IsDelete");
        builder.Ignore(x => x.Active); // Computed property
        builder.Ignore(x => x.Name); // Computed property
    }
}
