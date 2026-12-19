using PropertyService.Domain.Exceptions;

namespace PropertyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed hash identifier for properties (used for public-facing URLs).
/// </summary>
public sealed record PropertyHashId
{
    public string Value { get; }

    private PropertyHashId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new PropertyDomainException("Property hash ID cannot be null or empty");
        Value = value;
    }

    /// <summary>
    /// Creates a PropertyHashId from a string value.
    /// </summary>
    public static PropertyHashId From(string value)
    {
        return new PropertyHashId(value);
    }

    public static implicit operator string(PropertyHashId hashId) => hashId.Value;
}

