using ApiKeyService.Domain.Exceptions;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace ApiKeyService.Domain.Entities;

/// <summary>
/// Represents an action that can be performed on resources (e.g., "read", "write", "admin", "list", "delete").
///
/// Business Rules:
/// - Code is required and must be lowercase alphanumeric
/// - Name is required
/// - Code must be unique (enforced at database level)
/// </summary>
public sealed class ScopeAction : AggregateRoot<ScopeActionId>, IAuditable
{
    /// <summary>
    /// Action code (e.g., "read", "write", "list", "delete", "admin").
    /// Used in scope strings like "read:properties".
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// Human-readable action name (e.g., "Read", "Write", "List").
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Optional description of what this action allows.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Display order for UI presentation.
    /// </summary>
    public int DisplayOrder { get; private set; }

    /// <summary>
    /// Whether this action is active and can be used in new scope definitions.
    /// </summary>
    public bool IsActive { get; private set; }

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private ScopeAction() { } // EF Core parameterless constructor

    /// <summary>
    /// Creates a new scope action.
    /// </summary>
    public static ScopeAction Create(string code, string name, string? description = null, int displayOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ScopeDomainException("Action code is required");

        if (string.IsNullOrWhiteSpace(name))
            throw new ScopeDomainException("Action name is required");

        var normalizedCode = code.Trim().ToLowerInvariant();
        ValidateCode(normalizedCode);

        var action = new ScopeAction
        {
            Id = ScopeActionId.Create(),
            Code = normalizedCode,
            Name = name.Trim(),
            Description = description?.Trim(),
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        return action;
    }

    /// <summary>
    /// Updates the action details.
    /// </summary>
    public void Update(string name, string? description, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ScopeDomainException("Action name is required");

        Name = name.Trim();
        Description = description?.Trim();
        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this action. Deactivated actions cannot be used in new scope definitions.
    /// </summary>
    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates this action.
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
    /// </summary>
    private static void ValidateCode(string code)
    {
        if (!code.All(c => char.IsLetterOrDigit(c) || c == '_'))
            throw new ScopeDomainException("Action code can only contain letters, numbers, and underscores");

        if (code.Length > 50)
            throw new ScopeDomainException("Action code cannot exceed 50 characters");
    }
}
