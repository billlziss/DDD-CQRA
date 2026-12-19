namespace ContentService.Domain.Entities;

/// <summary>
/// Manages access control for insight pages.
/// Access values: 1=Pending, 2=Requested, 3=Approved, 4=Denied
/// </summary>
public class InsightPageAccess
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

    protected InsightPageAccess() { }

    public static InsightPageAccess Create(
        int userId,
        int configurationId,
        int access = 2) // Default to "Requested"
    {
        return new InsightPageAccess
        {
            UserId = userId,
            ConfigurationId = configurationId,
            Access = access,
            CreatedBy = userId,
            CreatedDate = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
    }

    public void Approve(int approvedBy)
    {
        Access = 3;
        ApprovedBy = approvedBy;
        ApprovedDate = DateTime.UtcNow;
        UpdatedBy = approvedBy;
        UpdatedDate = DateTime.UtcNow;
        LastModifiedAt = DateTime.UtcNow;
    }

    public void Reject(int rejectedBy)
    {
        Access = 4;
        RejectedBy = rejectedBy;
        RejectedDate = DateTime.UtcNow;
        UpdatedBy = rejectedBy;
        UpdatedDate = DateTime.UtcNow;
        LastModifiedAt = DateTime.UtcNow;
    }
}
