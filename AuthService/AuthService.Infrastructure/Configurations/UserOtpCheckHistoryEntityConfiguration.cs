using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

public class UserOtpCheckHistoryEntityConfiguration : IEntityTypeConfiguration<UserOtpCheckHistory>
{
    public void Configure(EntityTypeBuilder<UserOtpCheckHistory> builder)
    {
        builder.ToTable("UserOtpCheckHistory");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.UserId).HasColumnName("UserId");
        builder.Property(x => x.Ip).HasColumnName("Ip");
        builder.Property(x => x.Otp).HasColumnName("Otp");
        builder.Property(x => x.Status).HasColumnName("Status");

        builder.Property(x => x.CreatedDate)
            .HasColumnName("CreatedDate")
            .HasColumnType("datetime2");

        builder.Property(x => x.UpdatedDate)
            .HasColumnName("UpdatedDate")
            .HasColumnType("datetime2");
    }
}



