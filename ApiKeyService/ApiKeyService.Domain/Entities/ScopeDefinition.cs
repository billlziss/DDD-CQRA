using ApiKeyService.Domain.Exceptions;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace ApiKeyService.Domain.Entities;

/// <summary>
/// Represents a scope (permission) definition in the system.
/// Scopes are used for fine-grained access control (e.g., "read:properties", "write:users").
///
/// Business Rules:
/// - ActionId and ResourceId are required (referential integrity)
/// - ScopeString is computed from Action.Code:Resource.Code
/// - Wildcard scopes (e.g., "admin:*") have IsWildcard = true
/// </summary>
public sealed class ScopeDefinition : AggregateRoot<ScopeDefinitionId>, IAuditable
{
    /// <summary>
    /// Foreign key to ScopeAction.
    /// </summary>
    public ScopeActionId ActionId { get; private set; } = null!;

    /// <summary>
    /// Foreign key to ScopeResource.
    /// </summary>
    public ScopeResourceId ResourceId { get; private set; } = null!;

    /// <summary>
    /// The scope string in format "action:resource" (e.g., "read:properties", "admin:*").
    /// Computed from Action.Code:Resource.Code.
    /// </summary>
    public string ScopeString { get; private set; } = string.Empty;

    /// <summary>
    /// Optional description of what this scope allows.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Whether this is a wildcard scope (e.g., "admin:*").
    /// Wildcard scopes grant access to all resources for the given action.
    /// </summary>
    public bool IsWildcard { get; private set; }

    /// <summary>
    /// Whether this scope definition is active and can be used.
    /// </summary>
    public bool IsActive { get; private set; }

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// User who created this scope definition.
    /// </summary>
    public UserId? CreatedBy { get; private set; }

    /// <summary>
    /// User who last updated this scope definition.
    /// </summary>
    public UserId? UpdatedBy { get; private set; }

    private ScopeDefinition() { } // EF Core parameterless constructor

    /// <summary>
    /// Creates a new scope definition from action and resource.
    /// </summary>
    public static ScopeDefinition Create(
        ScopeActionId actionId,
        ScopeResourceId resourceId,
        string actionCode,
        string resourceCode,
        string? description = null,
        UserId? createdBy = null)
    {
        if (actionId == null)
            throw new ScopeDomainException("Action ID is required");

        if (resourceId == null)
            throw new ScopeDomainException("Resource ID is required");

        if (string.IsNullOrWhiteSpace(actionCode))
            throw new ScopeDomainException("Action code is required");

        if (string.IsNullOrWhiteSpace(resourceCode))
            throw new ScopeDomainException("Resource code is required");

        var scopeString = $"{actionCode.ToLowerInvariant()}:{resourceCode.ToLowerInvariant()}";
        var isWildcard = resourceCode == "*";

        var scopeDefinition = new ScopeDefinition
        {
            Id = ScopeDefinitionId.Create(),
            ActionId = actionId,
            ResourceId = resourceId,
            ScopeString = scopeString,
            Description = description?.Trim(),
            IsWildcard = isWildcard,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };
        return scopeDefinition;
    }

    /// <summary>
    /// Updates the description of this scope definition.
    /// </summary>
    public void UpdateDescription(string? description, UserId? updatedBy = null)
    {
        Description = description?.Trim();
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    /// <summary>
    /// Deactivates this scope definition.
    /// Deactivated scopes cannot be assigned to new API keys.
    /// </summary>
    public void Deactivate(UserId? updatedBy = null)
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    /// <summary>
    /// Activates this scope definition.
    /// Active scopes can be assigned to API keys.
    /// </summary>
    public void Activate(UserId? updatedBy = null)
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
}
