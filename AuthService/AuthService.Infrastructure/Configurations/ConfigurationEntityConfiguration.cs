using AuthService.Domain.Entities;
using AuthService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

/// <summary>
/// EF Core configuration for Configuration entity (multi-tenant support).
/// Maps to existing Configurations table in datum_api database.
/// Key schema details:
///   - ConfigurationId is IDENTITY primary key
///   - ActivationKey, SiteName, SiteUrl are nvarchar(max)
///   - datetime2 for date columns
/// </summary>
public class ConfigurationEntityConfiguration : IEntityTypeConfiguration<Configuration>
{
    public void Configure(EntityTypeBuilder<Configuration> builder)
    {
        builder.ToTable("Configurations");

        // Ignore properties not persisted
        builder.Ignore(c => c.CreatedDate); // Legacy property - use CreatedAt mapped to CreatedDate
        builder.Ignore(c => c.DomainEvents); // Domain events are not persisted

        // Configure ConfigurationId as primary key with value object conversion
        // ConfigurationId is IDENTITY in datum_api
        builder.Property(c => c.Id)
            .HasConversion(
                id => id.Value,
                value => ConfigurationId.From(value))
            .HasColumnName("ConfigurationId")
            .UseIdentityColumn();
        builder.HasKey(c => c.Id);

        // Map properties matching datum_api schema (all are nvarchar(max))
        builder.Property(c => c.SiteName)
            .HasColumnType("nvarchar(max)");

        builder.Property(c => c.SiteUrl)
            .HasColumnType("nvarchar(max)");

        builder.Property(c => c.ActivationKey)
            .HasColumnType("nvarchar(max)");

        // ConfigurationStatus value object conversion - maps to "Status" column
        builder.Property(c => c.Status)
            .HasConversion(
                status => status.IntValue,
                value => ConfigurationStatus.From(value))
            .HasColumnName("Status");

        // Date columns use datetime2 in datum_api
        builder.Property(c => c.ActiveDate)
            .HasColumnType("datetime2");

        builder.Property(c => c.ExpiredDate)
            .HasColumnType("datetime2");

        // Map audit properties to actual database column names
        builder.Property(c => c.CreatedAt)
            .HasColumnName("CreatedDate")
            .HasColumnType("datetime2");

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("UpdatedDate")
            .HasColumnType("datetime2");

        builder.Property(c => c.FromEmail);
        builder.Property(c => c.EmailSignature);

        // datum_api has an index on AssociatedUserId, not ActivationKey
        // Don't add indexes that don't exist in the original schema
        builder.HasIndex(c => c.AssociatedUserId)
            .IsUnique()
            .HasFilter("[AssociatedUserId] IS NOT NULL");
    }
}


