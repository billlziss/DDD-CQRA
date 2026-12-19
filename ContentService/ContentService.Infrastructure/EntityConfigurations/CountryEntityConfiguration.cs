using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class CountryEntityConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasColumnName("Code").HasMaxLength(10);
        builder.Property(x => x.CountryName).HasColumnName("CountryName").HasMaxLength(100);
        builder.Ignore(x => x.Active); // Countries table doesn't have Active column
        builder.Ignore(x => x.Name); // Computed property
    }
}
