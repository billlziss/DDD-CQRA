using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class InvestorTypeEntityConfiguration : IEntityTypeConfiguration<InvestorType>
{
    public void Configure(EntityTypeBuilder<InvestorType> builder)
    {
        builder.ToTable("InvestorType"); 
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.Type).HasColumnName("Type").HasMaxLength(100);
        builder.Property(x => x.Active).HasColumnName("Active");
    }
}
