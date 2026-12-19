namespace Datum.Shared.Domain.Auditing;

/// <summary>
/// Interface for entities that support soft deletion.
/// Soft-deleted entities are marked as deleted but not physically removed from storage.
/// </summary>
public interface ISoftDeletable
{
    /// <summary>
    /// Indicates whether the entity has been soft-deleted.
    /// </summary>
    bool IsDeleted { get; }

    /// <summary>
    /// The timestamp when the entity was soft-deleted.
    /// Null if the entity has not been deleted.
    /// </summary>
    DateTime? DeletedAt { get; }
}
