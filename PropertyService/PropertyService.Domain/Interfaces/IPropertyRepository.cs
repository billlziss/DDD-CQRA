using PropertyService.Domain.Entities;
using PropertyService.Domain.Models;
using PropertyService.Domain.ValueObjects;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for Property aggregate root.
/// </summary>
public interface IPropertyRepository
{
    /// <summary>
    /// Gets a property by its ID.
    /// </summary>
    Task<Property?> GetByIdAsync(PropertyId id, CancellationToken ct = default);

    /// <summary>
    /// Gets a property by its hash ID.
    /// </summary>
    Task<Property?> GetByHashIdAsync(string hashId, CancellationToken ct = default);

    /// <summary>
    /// Gets a property by its GUID.
    /// </summary>
    Task<Property?> GetByGuidAsync(string guid, CancellationToken ct = default);

    /// <summary>
    /// Gets a property by URL slug.
    /// </summary>
    Task<Property?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default);

    /// <summary>
    /// Gets all properties matching the specified criteria.
    /// </summary>
    Task<IEnumerable<Property>> SearchAsync(
        int? configurationId = null,
        int? propertyStatusId = null,
        int? entityStatusId = null,
        bool? isFeatured = null,
        CancellationToken ct = default);

    /// <summary>
    /// Adds a new property.
    /// </summary>
    Task AddAsync(Property property, CancellationToken ct = default);

    /// <summary>
    /// Updates an existing property.
    /// </summary>
    Task UpdateAsync(Property property, CancellationToken ct = default);

    /// <summary>
    /// Deletes a property (soft delete by setting EntityStatusId).
    /// </summary>
    Task DeleteAsync(Property property, CancellationToken ct = default);

    /// <summary>
    /// Checks if a property exists with the given hash ID.
    /// </summary>
    Task<bool> ExistsByHashIdAsync(string hashId, CancellationToken ct = default);

    /// <summary>
    /// Checks if a property exists with the given URL slug.
    /// </summary>
    Task<bool> ExistsByUrlSlugAsync(string urlSlug, CancellationToken ct = default);
    
    /// <summary>
    /// Gets featured property listings.
    /// </summary>
    Task<IEnumerable<Property>> GetFeaturedListingsAsync(
        int? configurationId = null,
        int? userId = null,
        CancellationToken ct = default);
    
    /// <summary>
    /// Gets total count of properties matching filter criteria.
    /// </summary>
    Task<int> GetTotalByFilterAsync(
        int? configurationId = null,
        int? propertyStatusId = null,
        int? entityStatusId = null,
        bool? isFeatured = null,
        CancellationToken ct = default);

    /// <summary>
    /// Advanced search with all filters from datum_child_api.
    /// Returns properties with related address and financial details.
    /// </summary>
    Task<(IEnumerable<PropertySearchResult> Results, int TotalCount)> AdvancedSearchAsync(
        PropertySearchFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Gets properties by multiple IDs.
    /// </summary>
    Task<IEnumerable<Property>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
}

