using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

public class PasswordResetEntityConfiguration : IEntityTypeConfiguration<PasswordReset>
{
    public void Configure(EntityTypeBuilder<PasswordReset> builder)
    {
        builder.ToTable("PasswordResets");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.UserId).HasColumnName("UserId");
        builder.Property(x => x.IsForgot).HasColumnName("IsForgot");
        builder.Property(x => x.OneTimePasswordExpiryDate).HasColumnName("OneTimePasswordExpiryDate");
        builder.Property(x => x.OneTimePassword).HasColumnName("OneTimePassword");
        builder.Property(x => x.Attempt).HasColumnName("Attempt");
        builder.Property(x => x.ResendAttempts).HasColumnName("ResendAttempts");
        builder.Property(x => x.Token).HasColumnName("Token");

        builder.Property(x => x.CreatedDate)
            .HasColumnName("CreatedDate")
            .HasColumnType("datetime2");

        builder.Property(x => x.UpdatedDate)
            .HasColumnName("UpdatedDate")
            .HasColumnType("datetime2");
    }
}



