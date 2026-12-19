using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

public class UserAddressDetailsEntityConfiguration : IEntityTypeConfiguration<UserAddressDetails>
{
    public void Configure(EntityTypeBuilder<UserAddressDetails> builder)
    {
        builder.ToTable("UserAddressDetails");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.UserId).HasColumnName("UserId");
        builder.Property(x => x.Street).HasColumnName("Street");
        builder.Property(x => x.Suite).HasColumnName("Suite");
        builder.Property(x => x.City).HasColumnName("City");
        builder.Property(x => x.State).HasColumnName("State");
        builder.Property(x => x.ZipCode).HasColumnName("ZipCode");
        builder.Property(x => x.Address).HasColumnName("Address");
        builder.Property(x => x.Country).HasColumnName("Country");
        builder.Property(x => x.WorkPhone).HasColumnName("WorkPhone");
        builder.Property(x => x.MobilePhone).HasColumnName("MobilePhone");
    }
}



