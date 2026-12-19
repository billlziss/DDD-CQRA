using Datum.Shared.Domain;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Events;

/// <summary>
/// Domain event raised when a document directory is created.
/// </summary>
public sealed record DocumentDirectoryCreatedEvent : IDomainEvent
{
    public int DirectoryId { get; init; }
    public int PropertyId { get; init; }
    public string Name { get; init; } = string.Empty;
    public DocumentAccessLevel AccessLevel { get; init; }
    public int? CreatedBy { get; init; }
    public int? ConfigurationId { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

