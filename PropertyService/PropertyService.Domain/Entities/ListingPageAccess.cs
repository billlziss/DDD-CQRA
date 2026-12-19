namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents listing page access control (maps to ListingPageAccess table).
/// Controls user access to property listing pages based on industry role.
/// </summary>
public class ListingPageAccess
{
    public int Id { get; private set; }
    public int? IndustryRoleId { get; private set; }
    public int? UserId { get; private set; }
    public string? Email { get; private set; }
    public int? Access { get; private set; }
    public bool? HasDefaultAccess { get; private set; }
    public int? ConfigurationId { get; private set; }
    public int? ApprovedBy { get; private set; }
    public DateTime? ApprovedDate { get; private set; }
    public int? RejectedBy { get; private set; }
    public DateTime? RejectedDate { get; private set; }
    public int? CreatedBy { get; private set; }
    public DateTime? CreatedDate { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime? UpdatedDate { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    protected ListingPageAccess() { }

    public static ListingPageAccess CreateAccessRequest(int userId, int configurationId)
    {
        return new ListingPageAccess
        {
            UserId = userId,
            Access = 2, // Requested
            CreatedBy = userId,
            CreatedDate = DateTime.UtcNow,
            ConfigurationId = configurationId
        };
    }

    public void UpdateToRequested(int userId, int configurationId)
    {
        Access = 2; // Requested
        UpdatedBy = userId;
        UpdatedDate = DateTime.UtcNow;
        RejectedBy = null;
        RejectedDate = null;
        ConfigurationId = configurationId;
    }
}
