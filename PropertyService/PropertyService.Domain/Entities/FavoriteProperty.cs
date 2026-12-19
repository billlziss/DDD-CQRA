using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a user's favorite property.
/// Maps to the FavoriteProperty table in datum_api database.
/// </summary>
public sealed class FavoriteProperty : Entity<FavoritePropertyId>, IAuditable
{
    public int PropertyId { get; private set; }
    public int AdminId { get; private set; } // UserId in datum_child_api
    public bool Favorite { get; private set; }
    public int? ConfigurationId { get; private set; }

    // Audit
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private FavoriteProperty() { } // EF Core

    public static FavoriteProperty Create(
        int propertyId,
        int userId,
        int? configurationId = null)
    {
        return new FavoriteProperty
        {
            Id = FavoritePropertyId.Create(),
            PropertyId = propertyId,
            AdminId = userId,
            Favorite = true,
            ConfigurationId = configurationId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void ToggleFavorite()
    {
        Favorite = !Favorite;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetFavorite(bool isFavorite)
    {
        Favorite = isFavorite;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Strongly-typed identifier for FavoriteProperty.
/// </summary>
public sealed record FavoritePropertyId : StronglyTypedIntId
{
    private FavoritePropertyId(int value) : base(value) { }

    public static FavoritePropertyId From(int value)
    {
        if (value < 0)
            throw new ArgumentException("FavoriteProperty ID cannot be negative", nameof(value));
        return new FavoritePropertyId(value);
    }

    public static FavoritePropertyId Create() => new FavoritePropertyId(0);
}
