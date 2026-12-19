using Datum.Shared.Domain.Abstractions;

namespace Datum.Shared.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for users across all microservices.
/// </summary>
public sealed record UserId : StronglyTypedIntId
{
    private UserId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates a UserId from an existing integer value.
    /// Validates that the value is greater than zero.
    /// </summary>
    public static UserId From(int value)
    {
        ValidatePositive(value, nameof(UserId));
        return new UserId(value);
    }

    /// <summary>
    /// Creates a new UserId placeholder for entities that will have their ID assigned by the database.
    /// </summary>
    public static UserId Create() => new UserId(0);
}
