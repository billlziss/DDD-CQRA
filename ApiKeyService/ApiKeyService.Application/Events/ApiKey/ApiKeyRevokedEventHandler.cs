using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Events;
using Datum.Shared.Application;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Events;

public class ApiKeyRevokedEventHandler : INotificationHandler<DomainEventNotification<ApiKeyRevokedEvent>>
{
    private readonly ILogger<ApiKeyRevokedEventHandler> _logger;
    private readonly IApiKeyValidationCache _validationCache;

    public ApiKeyRevokedEventHandler(
        ILogger<ApiKeyRevokedEventHandler> logger,
        IApiKeyValidationCache validationCache)
    {
        _logger = logger;
        _validationCache = validationCache;
    }

    public Task Handle(DomainEventNotification<ApiKeyRevokedEvent> notification, CancellationToken ct)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogInformation(
            "Domain Event: API Key Revoked - KeyId: {ApiKeyId}, UserId: {UserId}, RevokedBy: {RevokedBy}",
            domainEvent.ApiKeyId,
            domainEvent.UserId,
            domainEvent.RevokedBy);

        // Invalidate cache entries for the revoked key
        _validationCache.InvalidateByApiKeyId(domainEvent.ApiKeyId.Value);
        _logger.LogDebug("Invalidated validation cache for revoked API key {ApiKeyId}", domainEvent.ApiKeyId);

        return Task.CompletedTask;
    }
}
