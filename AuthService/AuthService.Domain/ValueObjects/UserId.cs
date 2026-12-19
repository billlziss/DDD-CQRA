using AuthService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace AuthService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for users within the Auth bounded context.
/// </summary>
public sealed record UserId : StronglyTypedIntId
{
    private UserId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates a UserId from an integer value.
    /// </summary>
    public static UserId From(int value)
    {
        if (value <= 0)
            throw new AuthDomainException("User ID must be greater than zero");
        return new UserId(value);
    }

    /// <summary>
    /// Creates a new UserId placeholder for database-assigned IDs.
    /// </summary>
    public static UserId Create() => new UserId(0);
}

