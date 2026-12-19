using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class BrokerTypeEntityConfiguration : IEntityTypeConfiguration<BrokerType>
{
    public void Configure(EntityTypeBuilder<BrokerType> builder)
    {
        builder.ToTable("BrokerType");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.Type).HasColumnName("Type").HasMaxLength(100);
        builder.Property(x => x.Active).HasColumnName("Active");
        builder.Property(x => x.IsAdminType).HasColumnName("IsAdminType");
    }
}
