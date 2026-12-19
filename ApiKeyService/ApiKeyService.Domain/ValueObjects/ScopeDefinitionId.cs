using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for scope definitions.
/// </summary>
public sealed record ScopeDefinitionId : StronglyTypedIntId
{
    private ScopeDefinitionId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates a ScopeDefinitionId from an integer value.
    /// </summary>
    public static ScopeDefinitionId From(int value)
    {
        if (value <= 0)
            throw new ScopeDomainException("Scope Definition ID must be greater than zero");
        return new ScopeDefinitionId(value);
    }

    /// <summary>
    /// Creates a new ScopeDefinitionId placeholder for database-assigned IDs.
    /// </summary>
    public static ScopeDefinitionId Create() => new ScopeDefinitionId(0);
}
