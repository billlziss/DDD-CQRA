namespace Datum.Shared.Domain;

/// <summary>
/// Marker interface for integration events.
/// Integration events are domain events that cross service boundaries and are published to a message bus.
/// </summary>
public interface IIntegrationEvent : IDomainEvent
{
    /// <summary>
    /// Unique identifier for this integration event instance.
    /// Used for idempotency and duplicate detection.
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    /// The name of the service that published this event.
    /// </summary>
    string SourceService { get; }
}

