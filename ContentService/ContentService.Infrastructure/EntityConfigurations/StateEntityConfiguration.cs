using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class StateEntityConfiguration : IEntityTypeConfiguration<State>
{
    public void Configure(EntityTypeBuilder<State> builder)
    {
        builder.ToTable("States");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasColumnName("Code").HasMaxLength(10);
        builder.Property(x => x.StateName).HasColumnName("StateName").HasMaxLength(100);
        // States table doesn't have CountryId or Active columns in datum_api
        // Note: CountryId and Active properties were removed from State entity
        builder.Ignore(x => x.Name); // Computed property
    }
}
