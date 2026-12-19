using AuthService.Domain.Entities;
using AuthService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

/// <summary>
/// EF Core configuration for User entity.
/// Maps to existing Users table in datum_api database.
/// Key schema details from datum_api:
///   - UserName property maps to "Username" column (lowercase 'n')
///   - PasswordHash property maps to "Password" column
///   - Has trigger trg_Users_To_UserWatermark
///   - CreatedDate, UpdatedDate columns (datetime2)
///   - Status column (int)
/// </summary>
public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Configure table with trigger - this tells EF Core not to use OUTPUT clause
        // The Users table has database triggers which conflict with OUTPUT clauses
        builder.ToTable("Users", t => t.HasTrigger("trg_Users_To_UserWatermark"));
        builder.HasKey(u => u.Id);

        // IMPORTANT: Ignore properties that don't exist in database
        builder.Ignore(u => u.PhoneNumber); // Not used in datum_api Users table
        builder.Ignore(u => u.PhoneNumberConfirmed); // Not used in datum_api Users table
        builder.Ignore(u => u.CreatedDate); // Legacy property - use CreatedAt mapped to CreatedDate
        builder.Ignore(u => u.DomainEvents); // Domain events are not persisted
        builder.Ignore(u => u.PasswordHashType); // Doesn't exist in datum_api database

        // Map UserName to "Username" column (note the lowercase 'n' in database!)
        builder.Property(u => u.UserName)
            .HasColumnName("Username")
            .HasMaxLength(256)
            .HasColumnType("nvarchar(256)");

        // Map PasswordHash (from IdentityUser) to existing "Password" column
        builder.Property(u => u.PasswordHash)
            .HasColumnName("Password")
            .HasColumnType("nvarchar(max)");

        // Map custom properties matching datum_api schema
        builder.Property(u => u.FirstName)
            .HasColumnType("varchar(50)");

        builder.Property(u => u.LastName)
            .HasColumnType("varchar(50)");

        builder.Property(u => u.Guid)
            .HasColumnType("varchar(32)");

        // Email in datum_api is varchar(255), not nvarchar(256)
        builder.Property(u => u.Email)
            .HasMaxLength(256)
            .HasColumnType("varchar(255)");

        // UserStatus value object conversion - maps to "Status" column
        builder.Property(u => u.UserStatus)
            .HasConversion(
                status => status.IntValue,
                value => UserStatus.From(value))
            .HasColumnName("Status");

        // Map audit properties to actual database column names
        // datum_api uses datetime2 for these columns
        builder.Property(u => u.CreatedAt)
            .HasColumnName("CreatedDate")
            .HasColumnType("datetime2");

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("UpdatedDate")
            .HasColumnType("datetime2");

        // Agent/profile fields
        builder.Property(u => u.Title);
        builder.Property(u => u.ProfileImage);
        builder.Property(u => u.Bio);
        builder.Property(u => u.LinkedIn);
        builder.Property(u => u.IsWebsiteVisibility);
        builder.Property(u => u.DisplayOrder);
        builder.Property(u => u.AdminTypeId);
        builder.Property(u => u.EntityStatusId);

        // NormalizedEmail and NormalizedUserName indexes (matching datum_api)
        builder.HasIndex(u => u.NormalizedEmail)
            .HasDatabaseName("EmailIndex");

        builder.HasIndex(u => u.NormalizedUserName)
            .IsUnique()
            .HasDatabaseName("UserNameIndex")
            .HasFilter("[NormalizedUserName] IS NOT NULL");
    }
}


