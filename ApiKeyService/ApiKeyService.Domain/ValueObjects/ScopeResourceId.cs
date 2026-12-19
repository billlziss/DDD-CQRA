using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for scope resources.
/// </summary>
public sealed record ScopeResourceId : StronglyTypedIntId
{
    private ScopeResourceId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates a ScopeResourceId from an integer value.
    /// </summary>
    public static ScopeResourceId From(int value)
    {
        if (value <= 0)
            throw new ScopeDomainException("Scope Resource ID must be greater than zero");
        return new ScopeResourceId(value);
    }

    /// <summary>
    /// Creates a new ScopeResourceId placeholder for database-assigned IDs.
    /// </summary>
    public static ScopeResourceId Create() => new ScopeResourceId(0);
}
