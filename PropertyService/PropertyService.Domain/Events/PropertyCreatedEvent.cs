using Datum.Shared.Domain;

namespace PropertyService.Domain.Events;

/// <summary>
/// Domain event raised when a property is created.
/// </summary>
public sealed record PropertyCreatedEvent : IDomainEvent
{
    public int PropertyId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int CreatedBy { get; init; }
    public int? ConfigurationId { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

