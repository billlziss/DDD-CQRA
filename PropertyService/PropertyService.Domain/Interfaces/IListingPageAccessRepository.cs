using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for ListingPageAccess entities.
/// </summary>
public interface IListingPageAccessRepository
{
    /// <summary>
    /// Gets listing page access by industry role and configuration.
    /// </summary>
    Task<ListingPageAccess?> GetByIndustryRoleAsync(
        int industryRoleId,
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets listing page access by user ID and configuration.
    /// </summary>
    Task<ListingPageAccess?> GetByUserIdAsync(
        int userId,
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets listing page access by user ID or email and configuration.
    /// </summary>
    Task<ListingPageAccess?> GetByUserIdOrEmailAsync(
        int userId,
        string email,
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Checks if all industry roles (1, 2, 3) have default access for a configuration.
    /// </summary>
    Task<bool> CheckAllIndustryRolesHaveDefaultAccessAsync(
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Creates or updates a listing page access request.
    /// </summary>
    Task<int> CreateOrUpdateAccessRequestAsync(
        int userId,
        int configurationId,
        int? existingId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets listing page access by ID.
    /// </summary>
    Task<ListingPageAccess?> GetByIdAsync(int id, CancellationToken ct = default);
}
