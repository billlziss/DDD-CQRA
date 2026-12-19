using Datum.Shared.Domain;

namespace PropertyService.Domain.Events;

/// <summary>
/// Domain event raised when a property page is viewed.
/// </summary>
public sealed record PropertyViewedEvent : IDomainEvent
{
    public int PropertyId { get; init; }
    public int? UserId { get; init; }
    public string? UserIpAddress { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

