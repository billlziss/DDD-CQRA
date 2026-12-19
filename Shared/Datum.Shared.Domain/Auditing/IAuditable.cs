namespace Datum.Shared.Domain.Auditing;

/// <summary>
/// Interface for entities that track creation and modification timestamps.
/// </summary>
public interface IAuditable
{
    /// <summary>
    /// The timestamp when the entity was created.
    /// </summary>
    DateTime CreatedAt { get; }

    /// <summary>
    /// The timestamp when the entity was last updated.
    /// Null if the entity has never been updated after creation.
    /// </summary>
    DateTime? UpdatedAt { get; }
}
