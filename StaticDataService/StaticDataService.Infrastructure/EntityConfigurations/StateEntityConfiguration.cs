using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.EntityConfigurations;

public class StateEntityConfiguration : IEntityTypeConfiguration<State>
{
    public void Configure(EntityTypeBuilder<State> builder)
    {
        builder.ToTable("States");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasColumnName("Code").HasMaxLength(10);
        builder.Property(x => x.StateName).HasColumnName("StateName").HasMaxLength(100);
        builder.Ignore(x => x.Name); 
    }
}
