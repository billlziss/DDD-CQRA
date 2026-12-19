using Datum.Shared.Domain.Abstractions;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Entities;

/// <summary>
/// Audit log for OM access changes.
/// Maps to DocumentVaultOMAccessHistory table.
/// </summary>
public sealed class DocumentOMAccessHistory : Entity<DocumentOMAccessHistoryId>
{
    public DocumentOMAccessId DocumentOMAccessId { get; private set; } = null!;
    public AccessRequestStatus PreviousStatus { get; private set; }
    public AccessRequestStatus NewStatus { get; private set; }
    public int? ChangedBy { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public string? Notes { get; private set; }

    private DocumentOMAccessHistory() { } // EF Core

    public static DocumentOMAccessHistory Create(
        DocumentOMAccessId documentOMAccessId,
        AccessRequestStatus previousStatus,
        AccessRequestStatus newStatus,
        int? changedBy = null,
        string? notes = null)
    {
        return new DocumentOMAccessHistory
        {
            Id = DocumentOMAccessHistoryId.Create(),
            DocumentOMAccessId = documentOMAccessId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            ChangedBy = changedBy,
            ChangedAt = DateTime.UtcNow,
            Notes = notes
        };
    }
}
