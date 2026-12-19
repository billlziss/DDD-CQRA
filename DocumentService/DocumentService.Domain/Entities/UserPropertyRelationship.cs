using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Entities;

/// <summary>
/// Represents the relationship between a user and a property for document access.
/// Maps to WPOsdUserPropertiesRelations table.
/// </summary>
public sealed class UserPropertyRelationship : Entity<UserPropertyRelationshipId>, IAuditable
{
    public int UserId { get; private set; }
    public int PropertyId { get; private set; }
    public string? DocId { get; private set; } // GUID for signed NDA

    // NDA Status
    public bool NdaSigned { get; private set; }
    public DateTime? NdaSignedDateTime { get; private set; }
    public string? NdaPdf { get; private set; }
    public string? NdaIp { get; private set; }

    // Due Diligence Status
    public DDRequestStatus DueDiligenceRequestStatus { get; private set; }
    public bool DdApproved { get; private set; }

    // Document Role
    public string DocumentRole { get; private set; } = "Public"; // Public, om, Due Diligence, High

    public int? ConfigurationId { get; private set; }

    // Audit
    public int? CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // DD approval tracking
    public DateTime? DdRequestedDateTime { get; private set; }
    public DateTime? DdApprovedDateTime { get; private set; }
    public int? DdApprovedByUserId { get; private set; }

    // Convenience properties for API compatibility
    public string? NdaDocId => DocId;
    public string? NdaPdfFileName => NdaPdf;
    public DateTime? NdaSignedDate => NdaSignedDateTime;
    public string? IpAddress => NdaIp;
    public DateTime? DdRequestedDate => DdRequestedDateTime;
    public DateTime? DdApprovedDate => DdApprovedDateTime;
    public int? DdApprovedBy => DdApprovedByUserId;

    private UserPropertyRelationship() { } // EF Core

    public static UserPropertyRelationship Create(
        int userId,
        int propertyId,
        int? configurationId = null,
        int? createdBy = null)
    {
        return new UserPropertyRelationship
        {
            Id = UserPropertyRelationshipId.Create(),
            UserId = userId,
            PropertyId = propertyId,
            NdaSigned = false,
            DueDiligenceRequestStatus = DDRequestStatus.None,
            DdApproved = false,
            DocumentRole = "Public",
            ConfigurationId = configurationId,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void SignNda(string docId, string? pdfFileName, string? ipAddress, int? updatedBy = null)
    {
        NdaSigned = true;
        NdaSignedDateTime = DateTime.UtcNow;
        DocId = docId;
        NdaPdf = pdfFileName;
        NdaIp = ipAddress;
        DocumentRole = "om";
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RequestDueDiligence(int? updatedBy = null)
    {
        DueDiligenceRequestStatus = DDRequestStatus.Requested;
        DdRequestedDateTime = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ApproveDueDiligence(int? approvedBy = null)
    {
        DueDiligenceRequestStatus = DDRequestStatus.Approved;
        DdApproved = true;
        DdApprovedDateTime = DateTime.UtcNow;
        DdApprovedByUserId = approvedBy;
        DocumentRole = "Due Diligence";
        UpdatedBy = approvedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RejectDueDiligence(int? rejectedBy = null)
    {
        DueDiligenceRequestStatus = DDRequestStatus.None;
        DdApproved = false;
        UpdatedBy = rejectedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetDocumentRole(string role, int? updatedBy = null)
    {
        DocumentRole = role;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanAccessOM() => NdaSigned;
    public bool CanAccessDueDiligence() => NdaSigned && DdApproved;
}
