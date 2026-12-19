using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

public class UserOtpCheckEntityConfiguration : IEntityTypeConfiguration<UserOtpCheck>
{
    public void Configure(EntityTypeBuilder<UserOtpCheck> builder)
    {
        builder.ToTable("UserOtpCheck");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.UserId).HasColumnName("UserId");
        builder.Property(x => x.Ip).HasColumnName("Ip");
        builder.Property(x => x.Otp).HasColumnName("Otp");
        builder.Property(x => x.OtpTime).HasColumnName("OtpTime");
        builder.Property(x => x.OtpLastSent).HasColumnName("OtpLastSent");
        builder.Property(x => x.OtpTries).HasColumnName("OtpTries");
        builder.Property(x => x.Status).HasColumnName("Status");
        builder.Property(x => x.VerificationAttempts).HasColumnName("VerificationAttempts");

        builder.Property(x => x.CreatedDate)
            .HasColumnName("CreatedDate")
            .HasColumnType("datetime2");

        builder.Property(x => x.UpdatedDate)
            .HasColumnName("UpdatedDate")
            .HasColumnType("datetime2");
    }
}



