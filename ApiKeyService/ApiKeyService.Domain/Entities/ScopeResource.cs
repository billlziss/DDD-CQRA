using ApiKeyService.Domain.Exceptions;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace ApiKeyService.Domain.Entities;

/// <summary>
/// Represents a resource that actions can be performed on (e.g., "properties", "contacts", "users", "apikeys").
///
/// Business Rules:
/// - Code is required and must be lowercase alphanumeric
/// - Name is required
/// - Code must be unique (enforced at database level)
/// </summary>
public sealed class ScopeResource : AggregateRoot<ScopeResourceId>, IAuditable
{
    /// <summary>
    /// Resource code (e.g., "properties", "contacts", "users").
    /// Used in scope strings like "read:properties".
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// Human-readable resource name (e.g., "Properties", "Contacts", "Users").
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Optional description of what this resource represents.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Display order for UI presentation.
    /// </summary>
    public int DisplayOrder { get; private set; }

    /// <summary>
    /// Whether this resource is active and can be used in new scope definitions.
    /// </summary>
    public bool IsActive { get; private set; }

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private ScopeResource() { } // EF Core parameterless constructor

    /// <summary>
    /// Creates a new scope resource.
    /// </summary>
    public static ScopeResource Create(string code, string name, string? description = null, int displayOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ScopeDomainException("Resource code is required");

        if (string.IsNullOrWhiteSpace(name))
            throw new ScopeDomainException("Resource name is required");

        var normalizedCode = code.Trim().ToLowerInvariant();
        ValidateCode(normalizedCode);

        var resource = new ScopeResource
        {
            Id = ScopeResourceId.Create(),
            Code = normalizedCode,
            Name = name.Trim(),
            Description = description?.Trim(),
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        return resource;
    }

    /// <summary>
    /// Updates the resource details.
    /// </summary>
    public void Update(string name, string? description, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ScopeDomainException("Resource name is required");

        Name = name.Trim();
        Description = description?.Trim();
        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this resource. Deactivated resources cannot be used in new scope definitions.
    /// </summary>
    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates this resource.
    /// </summary>
    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Validates that the code contains only valid characters.
    /// Allows '*' for wildcard resource.
    /// </summary>
    private static void ValidateCode(string code)
    {
        // Allow wildcard '*' as a special case
        if (code == "*")
            return;

        if (!code.All(c => char.IsLetterOrDigit(c) || c == '_'))
            throw new ScopeDomainException("Resource code can only contain letters, numbers, and underscores (or '*' for wildcard)");

        if (code.Length > 50)
            throw new ScopeDomainException("Resource code cannot exceed 50 characters");
    }
}
