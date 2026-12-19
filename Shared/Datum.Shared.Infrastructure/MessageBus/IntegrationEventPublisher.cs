using Datum.Shared.Application;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Datum.Shared.Infrastructure.MessageBus;

/// <summary>
/// MediatR notification handler that publishes integration events to the message bus.
/// This handler listens to all domain events and publishes integration events to the message bus.
/// </summary>
public class IntegrationEventPublisher : INotificationHandler<DomainEventNotification<IDomainEvent>>
{
    private readonly IMessageBus _messageBus;
    private readonly ILogger<IntegrationEventPublisher> _logger;

    public IntegrationEventPublisher(
        IMessageBus messageBus,
        ILogger<IntegrationEventPublisher> logger)
    {
        _messageBus = messageBus;
        _logger = logger;
    }

    public async Task Handle(DomainEventNotification<IDomainEvent> notification, CancellationToken ct)
    {
        var domainEvent = notification.DomainEvent;

        // Only publish integration events (events that implement IIntegrationEvent)
        if (domainEvent is IIntegrationEvent integrationEvent)
        {
            try
            {
                await _messageBus.PublishAsync(integrationEvent, ct);
                _logger.LogDebug(
                    "Published integration event to message bus: {EventType} (EventId: {EventId})",
                    integrationEvent.GetType().Name,
                    integrationEvent.EventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to publish integration event to message bus: {EventType} (EventId: {EventId})",
                    integrationEvent.GetType().Name,
                    integrationEvent.EventId);
                // Don't throw - allow in-process handlers to continue even if message bus fails
            }
        }
    }
}

