using PropertyService.Domain.Exceptions;
using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a property agent relationship.
/// Links a property to an agent/user.
/// </summary>
public sealed class PropertyAgent : Entity<PropertyAgentId>, IAuditable
{
    public PropertyId PropertyId { get; private set; }
    public int AgentId { get; private set; } // User ID
    
    public short SortOrder { get; private set; }
    public int EntityStatusId { get; private set; }
    
    // Notification settings
    public bool IsNotificationEnabled { get; private set; }
    public bool IsCANotificationEnabled { get; private set; }
    
    // Access settings
    public bool IsAdditionalAgent { get; private set; }
    public bool HasListingPageAccess { get; private set; }
    
    // Audit
    public int CreatedBy { get; private set; }
    public int? UpdatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PropertyAgent() { } // EF Core

    public static PropertyAgent Create(
        PropertyId propertyId,
        int agentId,
        int createdBy,
        short sortOrder = 0,
        bool isNotificationEnabled = false,
        bool isCANotificationEnabled = false,
        bool isAdditionalAgent = false,
        bool hasListingPageAccess = true)
    {
        return new PropertyAgent
        {
            Id = PropertyAgentId.Create(),
            PropertyId = propertyId,
            AgentId = agentId,
            SortOrder = sortOrder,
            EntityStatusId = 1, // Active
            IsNotificationEnabled = isNotificationEnabled,
            IsCANotificationEnabled = isCANotificationEnabled,
            IsAdditionalAgent = isAdditionalAgent,
            HasListingPageAccess = hasListingPageAccess,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        short? sortOrder = null,
        int? entityStatusId = null,
        bool? isNotificationEnabled = null,
        bool? isCANotificationEnabled = null,
        bool? isAdditionalAgent = null,
        bool? hasListingPageAccess = null,
        int? updatedBy = null)
    {
        if (sortOrder.HasValue) SortOrder = sortOrder.Value;
        if (entityStatusId.HasValue) EntityStatusId = entityStatusId.Value;
        if (isNotificationEnabled.HasValue) IsNotificationEnabled = isNotificationEnabled.Value;
        if (isCANotificationEnabled.HasValue) IsCANotificationEnabled = isCANotificationEnabled.Value;
        if (isAdditionalAgent.HasValue) IsAdditionalAgent = isAdditionalAgent.Value;
        if (hasListingPageAccess.HasValue) HasListingPageAccess = hasListingPageAccess.Value;
        if (updatedBy.HasValue) UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Strongly-typed identifier for property agents.
/// </summary>
public sealed record PropertyAgentId : StronglyTypedIntId
{
    private PropertyAgentId(int value) : base(value) { }

    public static PropertyAgentId From(int value)
    {
        if (value <= 0)
            throw new PropertyDomainException("Property Agent ID must be greater than zero");
        return new PropertyAgentId(value);
    }

    public static PropertyAgentId Create() => new PropertyAgentId(0);
}

