using ApiKeyService.Domain.Events;
using Datum.Shared.Application;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Events;

public class ApiKeyCreatedEventHandler : INotificationHandler<DomainEventNotification<ApiKeyCreatedEvent>>
{
    private readonly ILogger<ApiKeyCreatedEventHandler> _logger;

    public ApiKeyCreatedEventHandler(ILogger<ApiKeyCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<ApiKeyCreatedEvent> notification, CancellationToken ct)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogInformation(
            "Domain Event: API Key Created - KeyId: {ApiKeyId}, UserId: {UserId}, Label: {Label}",
            domainEvent.ApiKeyId,
            domainEvent.UserId,
            domainEvent.Label);

        // Here you could:
        // - Send notification email
        // - Update audit log
        // - Publish to message bus

        return Task.CompletedTask;
    }
}
