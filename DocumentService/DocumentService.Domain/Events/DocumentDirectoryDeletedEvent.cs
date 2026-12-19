using Datum.Shared.Domain;

namespace DocumentService.Domain.Events;

/// <summary>
/// Domain event raised when a document directory is deleted.
/// </summary>
public sealed record DocumentDirectoryDeletedEvent : IDomainEvent
{
    public int DirectoryId { get; init; }
    public int PropertyId { get; init; }
    public int? DeletedBy { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

