namespace Datum.Shared.Domain;

/// <summary>
/// Marker interface for domain events.
/// Domain events represent something significant that happened in the domain.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// The timestamp when this domain event occurred.
    /// </summary>
    DateTime OccurredOn { get; }
}
