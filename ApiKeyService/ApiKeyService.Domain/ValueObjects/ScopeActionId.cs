using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for scope actions.
/// </summary>
public sealed record ScopeActionId : StronglyTypedIntId
{
    private ScopeActionId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates a ScopeActionId from an integer value.
    /// </summary>
    public static ScopeActionId From(int value)
    {
        if (value <= 0)
            throw new ScopeDomainException("Scope Action ID must be greater than zero");
        return new ScopeActionId(value);
    }

    /// <summary>
    /// Creates a new ScopeActionId placeholder for database-assigned IDs.
    /// </summary>
    public static ScopeActionId Create() => new ScopeActionId(0);
}
