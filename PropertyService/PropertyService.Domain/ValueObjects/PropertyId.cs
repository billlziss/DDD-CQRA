using PropertyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace PropertyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for properties within the Property bounded context.
/// </summary>
public sealed record PropertyId : StronglyTypedIntId
{
    private PropertyId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates a PropertyId from an integer value.
    /// </summary>
    public static PropertyId From(int value)
    {
        if (value <= 0)
            throw new PropertyDomainException("Property ID must be greater than zero");
        return new PropertyId(value);
    }

    /// <summary>
    /// Creates a new PropertyId placeholder for database-assigned IDs.
    /// </summary>
    public static PropertyId Create() => new PropertyId(0);
}

