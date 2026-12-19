using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiKeyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the ScopeAction entity.
/// </summary>
public class ScopeActionEntityConfiguration : IEntityTypeConfiguration<ScopeAction>
{
    public void Configure(EntityTypeBuilder<ScopeAction> builder)
    {
        builder.ToTable("ScopeActions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => ScopeActionId.From(value))
            .HasColumnName("Id");

        builder.Property(x => x.Code)
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.Property(x => x.Name)
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnType("varchar(500)");

        builder.Property(x => x.DisplayOrder)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        // UpdatedAt is not persisted (ScopeActions table doesn't have UpdatedAt column)
        builder.Ignore(x => x.UpdatedAt);

        // Ignore domain events (not persisted)
        builder.Ignore(x => x.DomainEvents);
    }
}

