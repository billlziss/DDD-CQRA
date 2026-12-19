using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Events;
using Datum.Shared.Application;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Events;

public class ApiKeyRotatedEventHandler : INotificationHandler<DomainEventNotification<ApiKeyRotatedEvent>>
{
    private readonly ILogger<ApiKeyRotatedEventHandler> _logger;
    private readonly IApiKeyValidationCache _validationCache;

    public ApiKeyRotatedEventHandler(
        ILogger<ApiKeyRotatedEventHandler> logger,
        IApiKeyValidationCache validationCache)
    {
        _logger = logger;
        _validationCache = validationCache;
    }

    public Task Handle(DomainEventNotification<ApiKeyRotatedEvent> notification, CancellationToken ct)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogInformation(
            "Domain Event: API Key Rotated - OldKeyId: {OldApiKeyId}, NewKeyId: {NewApiKeyId}, UserId: {UserId}",
            domainEvent.OldApiKeyId,
            domainEvent.NewApiKeyId,
            domainEvent.UserId);

        // Invalidate old key cache entries (the old key is no longer valid)
        _validationCache.InvalidateByApiKeyId(domainEvent.OldApiKeyId.Value);
        _logger.LogDebug("Invalidated validation cache for rotated API key {OldApiKeyId}", domainEvent.OldApiKeyId);

        return Task.CompletedTask;
    }
}
