namespace Datum.Shared.Domain;

/// <summary>
/// Interface for dispatching domain events to their handlers.
/// </summary>
public interface IDomainEventDispatcher
{
    /// <summary>
    /// Dispatches a collection of domain events to their respective handlers.
    /// </summary>
    /// <param name="events">The domain events to dispatch.</param>
    /// <param name="ct">Cancellation token.</param>
    Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default);
}
