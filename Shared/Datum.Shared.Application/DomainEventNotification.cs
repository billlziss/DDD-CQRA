using MediatR;

namespace Datum.Shared.Application;

/// <summary>
/// Generic MediatR notification wrapper for domain events.
/// This eliminates the need for individual notification wrapper classes per domain event.
///
/// Usage:
/// - Create handlers that implement INotificationHandler&lt;DomainEventNotification&lt;YourDomainEvent&gt;&gt;
/// - The DomainEventDispatcher will wrap domain events in this notification and publish them
/// </summary>
/// <typeparam name="TDomainEvent">The domain event type</typeparam>
public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : Domain.IDomainEvent;
