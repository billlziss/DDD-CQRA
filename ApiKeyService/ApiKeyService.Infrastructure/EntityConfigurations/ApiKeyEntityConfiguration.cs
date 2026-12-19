using System.Text.Json;
using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiKeyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the ApiKey entity.
/// Configures database mapping, value conversions, and constraints.
/// </summary>
public class ApiKeyEntityConfiguration : IEntityTypeConfiguration<ApiKey>
{
    public void Configure(EntityTypeBuilder<ApiKey> builder)
    {
        builder.ToTable("ApiKeys");

        // Configure ApiKeyId as primary key with value object conversion
        // Id is an IDENTITY column, so database generates the value
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? ApiKeyService.Domain.ValueObjects.ApiKeyId.Create() : ApiKeyService.Domain.ValueObjects.ApiKeyId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        // CRITICAL: Tell EF Core to NEVER include Id in INSERT statements
        // This is required because value object conversions interfere with EF Core's
        // default "is this the default value" detection for IDENTITY columns
        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.UserId)
            .HasConversion(
                userId => userId.Value,
                value => UserId.From(value))
            .HasColumnName("UserId")
            .IsRequired();

        builder.Property(x => x.Label)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.KeyHash)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(x => x.KeyHash)
            .IsUnique();

        // Configure Scopes with JSON value converter (serialization in Infrastructure layer)
        // Store as JSON array of strings, convert to/from Scope value objects
        // Defensive: Filter out null/empty/invalid scopes when deserializing to prevent exceptions
        builder.Property(x => x.Scopes)
            .HasField("_scopes")
            .HasColumnName("Scopes")
            .HasMaxLength(500)
            .IsRequired()
            .HasConversion(
                scopes => JsonSerializer.Serialize(scopes.Select(s => s.Value).ToList(), (JsonSerializerOptions?)null),
                json => (JsonSerializer.Deserialize<List<string>>(json, (JsonSerializerOptions?)null) ?? new List<string>())
                    .Where(s => !string.IsNullOrWhiteSpace(s) && Scope.IsValid(s))
                    .Select(s => Scope.From(s))
                    .ToList(),
                new ValueComparer<IReadOnlyList<Scope>>(
                    (c1, c2) => c1!.Select(s => s.Value).SequenceEqual(c2!.Select(s => s.Value)),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.Value.GetHashCode())),
                    c => c.ToList()));

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        // UpdatedAt is not persisted (ApiKeys table doesn't have UpdatedAt column)
        builder.Ignore(x => x.UpdatedAt);

        builder.Property(x => x.ExpiresAt);

        builder.Property(x => x.LastUsedAt);

        builder.Property(x => x.RevokedAt);

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.RevokedBy)
            .HasMaxLength(50);
    }
}

