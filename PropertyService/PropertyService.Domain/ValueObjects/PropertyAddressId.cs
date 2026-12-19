using PropertyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace PropertyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for property addresses.
/// </summary>
public sealed record PropertyAddressId : StronglyTypedIntId
{
    private PropertyAddressId(int value) : base(value) { }

    public static PropertyAddressId From(int value)
    {
        if (value <= 0)
            throw new PropertyDomainException("Property Address ID must be greater than zero");
        return new PropertyAddressId(value);
    }

    public static PropertyAddressId Create() => new PropertyAddressId(0);
}

