using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the ExchangeStatus entity.
/// </summary>
public class ExchangeStatusEntityConfiguration : IEntityTypeConfiguration<ExchangeStatus>
{
    public void Configure(EntityTypeBuilder<ExchangeStatus> builder)
    {
        builder.ToTable("ExchangeStatus");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.ExchangeStatusName)
            .HasColumnName("ExchangeStatusName")
            .HasMaxLength(100);

        builder.Property(x => x.Code)
            .HasColumnName("Code")
            .HasMaxLength(50);

        builder.Property(x => x.Active)
            .HasColumnName("Active");
    }
}
