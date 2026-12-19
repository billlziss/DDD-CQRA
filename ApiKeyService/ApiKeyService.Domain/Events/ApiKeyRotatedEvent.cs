using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;

namespace ApiKeyService.Domain.Events;

public sealed record ApiKeyRotatedEvent(ApiKeyId OldApiKeyId, ApiKeyId NewApiKeyId, UserId UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

