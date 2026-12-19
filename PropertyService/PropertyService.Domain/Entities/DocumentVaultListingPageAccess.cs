namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents document vault listing page access control.
/// Maps to DocumentVaultListingPageAccess table.
/// Different from ListingPageAccess - this is property-specific.
/// </summary>
public class DocumentVaultListingPageAccess
{
    public int Id { get; private set; }
    public int? IndustryRoleId { get; private set; }
    public int? UserId { get; private set; }
    public string? UserEmail { get; private set; }
    public int? PropertyId { get; private set; }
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

    protected DocumentVaultListingPageAccess() { }

    public static DocumentVaultListingPageAccess CreateAccessRequest(int userId, int propertyId, int configurationId)
    {
        return new DocumentVaultListingPageAccess
        {
            UserId = userId,
            PropertyId = propertyId,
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
