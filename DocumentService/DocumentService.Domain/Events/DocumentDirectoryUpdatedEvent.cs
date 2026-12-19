using Datum.Shared.Domain;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Events;

/// <summary>
/// Domain event raised when a document directory is updated.
/// </summary>
public sealed record DocumentDirectoryUpdatedEvent : IDomainEvent
{
    public int DirectoryId { get; init; }
    public int PropertyId { get; init; }
    public string? Name { get; init; }
    public DocumentAccessLevel? AccessLevel { get; init; }
    public int? UpdatedBy { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

