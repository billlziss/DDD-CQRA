using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for FavoriteProperty entity.
/// </summary>
public interface IFavoritePropertyRepository
{
    /// <summary>
    /// Gets a favorite by user ID and property ID.
    /// </summary>
    Task<FavoriteProperty?> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default);

    /// <summary>
    /// Gets all favorites for a user with pagination.
    /// </summary>
    Task<IEnumerable<FavoriteProperty>> GetByUserIdAsync(int userId, int? configurationId = null, CancellationToken ct = default);

    /// <summary>
    /// Gets favorite property IDs for a user (for quick lookup).
    /// </summary>
    Task<IEnumerable<int>> GetFavoritePropertyIdsAsync(int userId, int? configurationId = null, CancellationToken ct = default);

    /// <summary>
    /// Checks if a property is favorited by a user.
    /// </summary>
    Task<bool> IsFavoriteAsync(int userId, int propertyId, CancellationToken ct = default);

    /// <summary>
    /// Adds a new favorite.
    /// </summary>
    Task AddAsync(FavoriteProperty favorite, CancellationToken ct = default);

    /// <summary>
    /// Updates an existing favorite.
    /// </summary>
    Task UpdateAsync(FavoriteProperty favorite, CancellationToken ct = default);

    /// <summary>
    /// Deletes a favorite.
    /// </summary>
    Task DeleteAsync(FavoriteProperty favorite, CancellationToken ct = default);

    /// <summary>
    /// Gets the total count of favorites for a user.
    /// </summary>
    Task<int> GetCountByUserIdAsync(int userId, int? configurationId = null, CancellationToken ct = default);
}
