using System.Text.Json;
using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiKeyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the EndpointScopeMapping entity.
/// </summary>
public class EndpointScopeMappingEntityConfiguration : IEntityTypeConfiguration<EndpointScopeMapping>
{
    public void Configure(EntityTypeBuilder<EndpointScopeMapping> builder)
    {
        builder.ToTable("EndpointScopeMappings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => ApiKeyService.Domain.ValueObjects.EndpointMappingId.From(value))
            .HasColumnName("Id");

        builder.Property(x => x.HttpMethod)
            .HasConversion(
                method => method.Value,
                value => HttpMethodType.From(value))
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.Route)
            .HasConversion(
                route => route.Value,
                value => Route.From(value))
            .HasColumnName("RoutePattern")
            .HasMaxLength(500)
            .IsRequired();

        // Configure RequiredScopes with JSON value converter (serialization in Infrastructure layer)
        // Converts List<Scope> to JSON array of strings for storage
        // Defensive: Filter out null/empty/invalid scopes when deserializing to prevent exceptions
        builder.Property(x => x.RequiredScopes)
            .HasField("_requiredScopes")
            .HasColumnName("AllowedScopes")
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

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        // UpdatedAt is not persisted (EndpointScopeMappings table doesn't have UpdatedAt column)
        builder.Ignore(x => x.UpdatedAt);

        builder.HasIndex(x => new { x.HttpMethod, x.Route })
            .IsUnique();
    }
}

