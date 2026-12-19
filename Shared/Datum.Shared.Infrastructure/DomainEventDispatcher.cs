using Datum.Shared.Application;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Datum.Shared.Infrastructure;

/// <summary>
/// MediatR-based implementation of IDomainEventDispatcher.
/// Wraps domain events in DomainEventNotification and publishes them via MediatR.
/// </summary>
public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IMediator _mediator;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(IMediator mediator, ILogger<DomainEventDispatcher> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default)
    {
        foreach (var domainEvent in events)
        {
            try
            {
                // Create generic notification wrapper using reflection
                // This eliminates the need for individual notification classes and switch statements
                var notification = CreateNotification(domainEvent);
                await _mediator.Publish(notification, ct);
                _logger.LogDebug("Dispatched domain event: {EventType}", domainEvent.GetType().Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error dispatching domain event: {EventType}", domainEvent.GetType().Name);
                // Continue with other events even if one fails
            }
        }
    }

    private static INotification CreateNotification(IDomainEvent domainEvent)
    {
        // Create DomainEventNotification<TDomainEvent> dynamically
        var eventType = domainEvent.GetType();
        var notificationType = typeof(DomainEventNotification<>).MakeGenericType(eventType);
        return (INotification)Activator.CreateInstance(notificationType, domainEvent)!;
    }
}
