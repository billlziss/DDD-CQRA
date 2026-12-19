using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

public class EmailOtpVerificationEntityConfiguration : IEntityTypeConfiguration<EmailOtpVerification>
{
    public void Configure(EntityTypeBuilder<EmailOtpVerification> builder)
    {
        builder.ToTable("EmailOtpVerification");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.Email).HasColumnName("Email");
        builder.Property(x => x.Otp).HasColumnName("Otp");
        builder.Property(x => x.IsActive).HasColumnName("IsActive");
        builder.Property(x => x.IsVerified).HasColumnName("IsVerified");
        builder.Property(x => x.RetryCount).HasColumnName("RetryCount");

        builder.Property(x => x.CreatedDate)
            .HasColumnName("CreatedDate")
            .HasColumnType("datetime2");

        builder.Property(x => x.LastModifiedAt)
            .HasColumnName("LastModifiedAt")
            .HasColumnType("datetime2");
    }
}



