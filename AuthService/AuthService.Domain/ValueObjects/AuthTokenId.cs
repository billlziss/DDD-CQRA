using AuthService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace AuthService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for authentication tokens.
/// </summary>
public sealed record AuthTokenId : StronglyTypedIntId
{
    private AuthTokenId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates an AuthTokenId from an integer value.
    /// </summary>
    public static AuthTokenId From(int value)
    {
        if (value <= 0)
            throw new AuthDomainException("Auth Token ID must be greater than zero");
        return new AuthTokenId(value);
    }

    /// <summary>
    /// Creates a new AuthTokenId placeholder for database-assigned IDs.
    /// </summary>
    public static AuthTokenId Create() => new AuthTokenId(0);
}

