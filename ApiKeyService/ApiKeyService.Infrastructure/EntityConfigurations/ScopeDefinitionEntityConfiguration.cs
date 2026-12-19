using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiKeyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the ScopeDefinition entity.
/// </summary>
public class ScopeDefinitionEntityConfiguration : IEntityTypeConfiguration<ScopeDefinition>
{
    public void Configure(EntityTypeBuilder<ScopeDefinition> builder)
    {
        builder.ToTable("ScopeDefinitions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => ScopeDefinitionId.From(value))
            .HasColumnName("Id");

        // Foreign key to ScopeAction
        builder.Property(x => x.ActionId)
            .HasConversion(
                id => id.Value,
                value => ScopeActionId.From(value))
            .HasColumnName("ActionId")
            .IsRequired();

        builder.HasIndex(x => x.ActionId);

        // Foreign key to ScopeResource
        builder.Property(x => x.ResourceId)
            .HasConversion(
                id => id.Value,
                value => ScopeResourceId.From(value))
            .HasColumnName("ResourceId")
            .IsRequired();

        builder.HasIndex(x => x.ResourceId);

        builder.Property(x => x.ScopeString)
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.HasIndex(x => x.ScopeString)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasColumnType("varchar(500)");

        builder.Property(x => x.IsWildcard)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        // UpdatedAt is not persisted (ScopeDefinitions table doesn't have UpdatedAt column)
        builder.Ignore(x => x.UpdatedAt);

        // Configure CreatedBy with value converter (UserId? value object)
        builder.Property(x => x.CreatedBy)
            .HasConversion(
                userId => userId != null ? userId.Value : (int?)null,
                value => value.HasValue && value.Value > 0 ? UserId.From(value.Value) : null)
            .HasColumnName("CreatedBy");

        // Configure UpdatedBy with value converter (UserId? value object)
        builder.Property(x => x.UpdatedBy)
            .HasConversion(
                userId => userId != null ? userId.Value : (int?)null,
                value => value.HasValue && value.Value > 0 ? UserId.From(value.Value) : null)
            .HasColumnName("UpdatedBy");

        // Ignore domain events (not persisted)
        builder.Ignore(x => x.DomainEvents);
    }
}

