using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Entities;

/// <summary>
/// Controls OM (Offering Memorandum) access permissions for users.
/// Maps to DocumentVaultOMAccess table.
/// </summary>
public sealed class DocumentOMAccess : Entity<DocumentOMAccessId>, IAuditable
{
    public DirectoryId DirectoryId { get; private set; } = null!;
    public int UserId { get; private set; }
    public string? UserEmail { get; private set; }
    public AccessRequestStatus Access { get; private set; }
    public int? IndustryRoleId { get; private set; }
    public int? ConfigurationId { get; private set; }

    // Audit
    public int? CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Convenience properties for API compatibility
    public DateTime? ModifiedAt => UpdatedAt;
    public int? ModifiedBy => UpdatedBy;

    private DocumentOMAccess() { } // EF Core

    public static DocumentOMAccess Create(
        DirectoryId directoryId,
        int userId,
        string? userEmail = null,
        int? industryRoleId = null,
        int? configurationId = null,
        int? createdBy = null)
    {
        return new DocumentOMAccess
        {
            Id = DocumentOMAccessId.Create(),
            DirectoryId = directoryId,
            UserId = userId,
            UserEmail = userEmail,
            Access = AccessRequestStatus.Requested,
            IndustryRoleId = industryRoleId,
            ConfigurationId = configurationId,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Approve(int? approvedBy = null)
    {
        Access = AccessRequestStatus.Approved;
        UpdatedBy = approvedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(int? rejectedBy = null)
    {
        Access = AccessRequestStatus.Rejected;
        UpdatedBy = rejectedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAccess(AccessRequestStatus status, int? updatedBy = null)
    {
        Access = status;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}
