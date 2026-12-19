using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

public class UserVerificationEntityConfiguration : IEntityTypeConfiguration<UserVerification>
{
    public void Configure(EntityTypeBuilder<UserVerification> builder)
    {
        builder.ToTable("UserVerification");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("Id");
        builder.Property(x => x.UserId).HasColumnName("UserId");

        builder.Property(x => x.IsEmailVerified).HasColumnName("IsEmailVerified");
        builder.Property(x => x.EmailVerifiedBy).HasColumnName("EmailVerifiedBy");
        builder.Property(x => x.EmailVerifiedDatetime).HasColumnName("EmailVerifiedDatetime");

        builder.Property(x => x.IsMobileVerified).HasColumnName("IsMobileVerified");
        builder.Property(x => x.MobileVerificationDatetime).HasColumnName("MobileVerificationDatetime");

        builder.Property(x => x.VerificationId).HasColumnName("VerificationId");
        builder.Property(x => x.IsAccountVerified).HasColumnName("IsAccountVerified");
        builder.Property(x => x.AccountVerifiedBy).HasColumnName("AccountVerifiedBy");
        builder.Property(x => x.AccountVerifiedDatetime).HasColumnName("AccountVerifiedDatetime");
        builder.Property(x => x.VerificationExpiryDate).HasColumnName("VerificationExpiryDate");
        builder.Property(x => x.AcquisitionCriteriaUpdatedBy).HasColumnName("AcquisitionCriteriaUpdatedBy");
        builder.Property(x => x.AcquisitionCriteriaDate).HasColumnName("AcquisitionCriteriaDate");
        builder.Property(x => x.ConfigurationId).HasColumnName("ConfigurationId");
        builder.Property(x => x.HostedConfigurationId).HasColumnName("HostedConfigurationId");
    }
}



