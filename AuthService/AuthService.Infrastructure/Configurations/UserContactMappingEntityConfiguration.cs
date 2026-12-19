using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

/// <summary>
/// EF Core configuration for UserContactMapping entity.
/// Maps to existing UserContactMapping table in datum_api database.
/// Used to filter deleted users during login (matches datum_api behavior).
/// </summary>
public class UserContactMappingEntityConfiguration : IEntityTypeConfiguration<UserContactMapping>
{
    public void Configure(EntityTypeBuilder<UserContactMapping> builder)
    {
        builder.ToTable("UserContactMapping");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserId)
            .IsRequired();

        builder.Property(u => u.UserTypeId)
            .HasColumnName("UserTypeId")
            .IsRequired(false);

        builder.Property(u => u.Status)
            .IsRequired();

        builder.Property(u => u.SubscriptionTypeId)
            .IsRequired(false);

        builder.Property(u => u.IndustryRoleId)
            .IsRequired(false);

        builder.Property(u => u.ConfigurationId)
            .IsRequired(false);

        builder.Property(u => u.BrokerTypeId)
            .IsRequired(false);

        builder.Property(u => u.InvestorTypeId)
            .IsRequired(false);

        // Configure relationship with User
        builder.HasOne(ucm => ucm.User)
            .WithMany(u => u.UserContactMapping)
            .HasForeignKey(ucm => ucm.UserId);
    }
}

