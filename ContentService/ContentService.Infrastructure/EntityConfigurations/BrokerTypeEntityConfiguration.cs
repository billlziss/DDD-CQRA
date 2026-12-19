using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the BrokerType entity.
/// </summary>
public class BrokerTypeEntityConfiguration : IEntityTypeConfiguration<BrokerType>
{
    public void Configure(EntityTypeBuilder<BrokerType> builder)
    {
        builder.ToTable("BrokerType"); // Matches datum_api table name (singular)

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.Type)
            .HasColumnName("Type")
            .HasMaxLength(100);

        builder.Property(x => x.Active)
            .HasColumnName("Active");

        builder.Property(x => x.IsAdminType)
            .HasColumnName("IsAdminType");
    }
}
