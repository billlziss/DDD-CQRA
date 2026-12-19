namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for UserNotification entities.
/// </summary>
public interface IUserNotificationRepository
{
    /// <summary>
    /// Creates a notification for listing page access request.
    /// </summary>
    Task CreateListingPageAccessNotificationAsync(
        int userId,
        int relatedUserId,
        int listingPageId,
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Creates a notification for privacy page access request.
    /// </summary>
    Task CreatePrivacyPageAccessNotificationAsync(
        int userId,
        int relatedUserId,
        int propertyId,
        int privacyPageRequestedId,
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets admin user IDs for a configuration to notify.
    /// </summary>
    Task<IEnumerable<int>> GetAdminUserIdsAsync(
        int configurationId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets property agent user IDs for notifications.
    /// </summary>
    Task<IEnumerable<int>> GetPropertyAgentUserIdsAsync(
        int propertyId,
        CancellationToken ct = default);
}
