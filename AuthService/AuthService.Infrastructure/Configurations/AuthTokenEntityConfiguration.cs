using AuthService.Domain.Entities;
using AuthService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AuthService.Infrastructure.Configurations;

/// <summary>
/// EF Core configuration for AuthToken entity.
/// Maps to existing UserRefreshTokens table in datum_api database.
/// The existing table schema:
///   - Id (int, IDENTITY)
///   - UserId (int, FK)
///   - RefreshToken (nvarchar(max))
///   - Fingerprint (nvarchar(max))
///   - LastRefreshedAt (datetime2)
///   - LastModifiedAt (datetime2, default getutcdate())
/// </summary>
public class AuthTokenEntityConfiguration : IEntityTypeConfiguration<AuthToken>
{
    public void Configure(EntityTypeBuilder<AuthToken> builder)
    {
        // Map to existing UserRefreshTokens table in datum_api database
        builder.ToTable("UserRefreshTokens");

        // IMPORTANT: Ignore properties that don't exist in UserRefreshTokens table
        builder.Ignore(t => t.DomainEvents); // Domain events are not persisted
        builder.Ignore(t => t.ApiContext); // Doesn't exist in table (defaults to "parent" in code)
        builder.Ignore(t => t.ConfigurationId); // Doesn't exist in table
        // Note: ExpiresAt is marked as [NotMapped] in entity, so it's automatically ignored
        builder.Ignore(t => t.IsRevoked); // Doesn't exist in table (defaults to false in code)
        builder.Ignore(t => t.CreatedAt); // Doesn't exist in table - initialize to default in code
        // Note: UpdatedAt is mapped to LastModifiedAt column (see below)

        // Configure AuthTokenId as primary key with value object conversion
        // Id is an IDENTITY column, so database generates the value
        builder.Property(t => t.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? AuthTokenId.Create() : AuthTokenId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(t => t.Id);

        // CRITICAL: Tell EF Core to NEVER include Id in INSERT statements
        // This is required because value object conversions interfere with EF Core's
        // default "is this the default value" detection for IDENTITY columns
        builder.Property(t => t.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        // Configure UserId as foreign key
        builder.Property(t => t.UserId)
            .HasColumnName("UserId")
            .IsRequired();
        
        // Configure relationship
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.NoAction); // Match datum_api behavior

        // Map properties that exist in UserRefreshTokens
        // RefreshToken in datum_api is nvarchar(max), not 255
        // Use value converter to handle NULL values in legacy data (converts NULL to empty string)
        // Mark as optional so EF Core knows the column can be NULL, then converter handles it
        var refreshTokenConverter = new ValueConverter<string, string>(
            v => v, // Model to provider: entity string to database string
            v => v ?? string.Empty); // Provider to model: database string (or NULL) to entity string (never null)
        
        builder.Property(t => t.RefreshToken)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false) // Column can be NULL in legacy data
            .HasConversion(refreshTokenConverter);

        // Fingerprint in datum_api is nvarchar(max), not 255
        builder.Property(t => t.Fingerprint)
            .HasColumnType("nvarchar(max)");

        // LastRefreshedAt exists in table
        builder.Property(t => t.LastRefreshedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // Map UpdatedAt (from IAuditable) to LastModifiedAt column in database
        // LastModifiedAt has default value getutcdate() in database and auto-updates on changes
        builder.Property(t => t.UpdatedAt)
            .HasColumnName("LastModifiedAt")
            .HasColumnType("datetime2")
            .IsRequired(false) // Column can be NULL initially
            .HasDefaultValueSql("getutcdate()")
            .ValueGeneratedOnAddOrUpdate(); // Auto-update on insert/update

        // Index on UserId (matching existing schema)
        builder.HasIndex(t => t.UserId);
    }
}


