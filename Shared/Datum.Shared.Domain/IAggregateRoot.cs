namespace Datum.Shared.Domain;

/// <summary>
/// Marker interface for aggregate roots in DDD.
/// Aggregate roots are the entry points to aggregate boundaries and manage domain events.
/// </summary>
public interface IAggregateRoot
{
    /// <summary>
    /// Gets the collection of domain events raised by this aggregate.
    /// </summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    /// <summary>
    /// Clears all domain events from the aggregate.
    /// Should be called after events have been dispatched.
    /// </summary>
    void ClearDomainEvents();
}
