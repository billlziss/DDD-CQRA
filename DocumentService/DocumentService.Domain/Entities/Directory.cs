using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;
using DocumentService.Domain.Events;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Entities;

/// <summary>
/// Represents a document directory aggregate root for a property.
/// Maps to DatumDirectory table.
/// </summary>
public sealed class DocumentDirectory : AggregateRoot<DirectoryId>, IAuditable
{
    public int PropertyId { get; private set; }
    public int? ParentId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? BlobContainer { get; private set; }
    public string? BlobPath { get; private set; }
    public int SortOrder { get; private set; }
    public int EntityStatusId { get; private set; }
    public int? ConfigurationId { get; private set; }

    // Document access level for this directory
    public DocumentAccessLevel AccessLevel { get; private set; }

    // Convenience properties
    public int Sort => SortOrder;
    public bool IsDeleted => EntityStatusId == 3;
    public DirectoryId? ParentDirectoryId => ParentId.HasValue ? DirectoryId.From(ParentId.Value) : null;

    // Audit
    public int? CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private DocumentDirectory() { } // EF Core

    public static DocumentDirectory Create(
        int propertyId,
        string name,
        int? parentId = null,
        string? blobContainer = null,
        string? blobPath = null,
        DocumentAccessLevel accessLevel = DocumentAccessLevel.Public,
        int? configurationId = null,
        int? createdBy = null)
    {
        var directory = new DocumentDirectory
        {
            Id = DirectoryId.Create(),
            PropertyId = propertyId,
            Name = name,
            ParentId = parentId,
            BlobContainer = blobContainer,
            BlobPath = blobPath,
            AccessLevel = accessLevel,
            SortOrder = 0,
            EntityStatusId = 1,
            ConfigurationId = configurationId,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        directory.AddDomainEvent(new DocumentDirectoryCreatedEvent
        {
            DirectoryId = directory.Id.Value,
            PropertyId = propertyId,
            Name = name,
            AccessLevel = accessLevel,
            CreatedBy = createdBy,
            ConfigurationId = configurationId
        });

        return directory;
    }

    public void Update(
        string? name = null,
        int? parentId = null,
        string? blobPath = null,
        DocumentAccessLevel? accessLevel = null,
        int? sortOrder = null,
        int? updatedBy = null)
    {
        var nameChanged = name != null && name != Name;
        var accessLevelChanged = accessLevel.HasValue && accessLevel.Value != AccessLevel;

        if (name != null) Name = name;
        if (parentId.HasValue) ParentId = parentId;
        if (blobPath != null) BlobPath = blobPath;
        if (accessLevel.HasValue) AccessLevel = accessLevel.Value;
        if (sortOrder.HasValue) SortOrder = sortOrder.Value;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;

        // Raise domain event if significant changes occurred
        if (nameChanged || accessLevelChanged)
        {
            AddDomainEvent(new DocumentDirectoryUpdatedEvent
            {
                DirectoryId = Id.Value,
                PropertyId = PropertyId,
                Name = nameChanged ? name : null,
                AccessLevel = accessLevelChanged ? accessLevel : null,
                UpdatedBy = updatedBy
            });
        }
    }

    public void Delete(int? deletedBy = null)
    {
        EntityStatusId = 3; // Deleted
        UpdatedBy = deletedBy;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new DocumentDirectoryDeletedEvent
        {
            DirectoryId = Id.Value,
            PropertyId = PropertyId,
            DeletedBy = deletedBy
        });
    }
}
