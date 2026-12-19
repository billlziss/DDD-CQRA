namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents user notification (maps to UserNotifications table).
/// Used to notify admins about access requests.
/// </summary>
public class UserNotification
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public bool IsRead { get; private set; }
    public int? EntityStatusId { get; private set; }
    public int? TypeId { get; private set; }
    public int? PropertyId { get; private set; }
    public int? RelatedUserId { get; private set; }
    public int? ConfigurationId { get; private set; }
    public string? AdditionalData { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }
    public int? HostedConfigurationId { get; private set; }
    public DateTime? CreatedDate { get; private set; }
    public int? InsightId { get; private set; }
    public int? DDRequestedId { get; private set; }
    public int? InsightPageId { get; private set; }
    public int? ListingPageId { get; private set; }
    public int? NoteMentionedId { get; private set; }
    public int? OMRequestedId { get; private set; }
    public int? PrivacyPageRequestedId { get; private set; }

    protected UserNotification() { }

    public static UserNotification CreateListingPageAccessNotification(
        int userId,
        int relatedUserId,
        int listingPageId,
        int configurationId)
    {
        return new UserNotification
        {
            UserId = userId,
            IsRead = false,
            EntityStatusId = 1,
            TypeId = 3, // Listing page access request
            PropertyId = null,
            RelatedUserId = relatedUserId,
            ConfigurationId = configurationId,
            AdditionalData = null,
            HostedConfigurationId = configurationId,
            CreatedDate = DateTime.UtcNow,
            InsightId = null,
            DDRequestedId = null,
            InsightPageId = null,
            ListingPageId = listingPageId,
            OMRequestedId = null
        };
    }

    public static UserNotification CreatePrivacyPageAccessNotification(
        int userId,
        int relatedUserId,
        int propertyId,
        int privacyPageRequestedId,
        int configurationId)
    {
        return new UserNotification
        {
            UserId = userId,
            IsRead = false,
            EntityStatusId = 1,
            TypeId = 18, // Privacy page access request (from datum_child_api)
            PropertyId = propertyId,
            RelatedUserId = relatedUserId,
            ConfigurationId = configurationId,
            AdditionalData = null,
            HostedConfigurationId = configurationId,
            CreatedDate = DateTime.UtcNow,
            InsightId = null,
            DDRequestedId = null,
            InsightPageId = null,
            ListingPageId = null,
            PrivacyPageRequestedId = privacyPageRequestedId,
            OMRequestedId = null
        };
    }
}
