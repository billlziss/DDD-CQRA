using Datum.Shared.Domain;

namespace PropertyService.Domain.Events;

/// <summary>
/// Domain event raised when a property is updated.
/// </summary>
public sealed record PropertyUpdatedEvent : IDomainEvent
{
    public int PropertyId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int? UpdatedBy { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

