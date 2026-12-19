using PropertyService.Domain.Entities;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for DocumentVaultListingPageAccess entities.
/// Handles property-level privacy access control.
/// </summary>
public interface IDocumentVaultListingPageAccessRepository
{
    /// <summary>
    /// Gets the privacy level for a property.
    /// </summary>
    Task<int?> GetPropertyPrivacyLevelAsync(int propertyId, CancellationToken ct = default);

    /// <summary>
    /// Checks if all industry roles (1, 2, 3) have default access for a property.
    /// </summary>
    Task<bool> CheckAllIndustryRolesHaveDefaultAccessAsync(int propertyId, CancellationToken ct = default);

    /// <summary>
    /// Gets access by industry role and property.
    /// </summary>
    Task<DocumentVaultListingPageAccess?> GetByIndustryRoleAsync(
        int industryRoleId,
        int propertyId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets access by user ID and property.
    /// </summary>
    Task<DocumentVaultListingPageAccess?> GetByUserIdAsync(
        int userId,
        int propertyId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets access by user ID or email and property.
    /// </summary>
    Task<DocumentVaultListingPageAccess?> GetByUserIdOrEmailAsync(
        int userId,
        string email,
        int propertyId,
        CancellationToken ct = default);

    /// <summary>
    /// Creates or updates an access request.
    /// </summary>
    Task<int> CreateOrUpdateAccessRequestAsync(
        int userId,
        int propertyId,
        int configurationId,
        int? existingId = null,
        CancellationToken ct = default);
}
