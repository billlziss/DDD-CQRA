using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class CountryEntityConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasColumnName("Code").HasMaxLength(10);
        builder.Property(x => x.CountryName).HasColumnName("CountryName").HasMaxLength(100);
        builder.Ignore(x => x.Active);
        builder.Ignore(x => x.Name); 
    }
}
