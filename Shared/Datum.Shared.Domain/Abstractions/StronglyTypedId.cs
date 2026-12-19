namespace Datum.Shared.Domain.Abstractions;

/// <summary>
/// Base record for strongly-typed identifiers.
/// Provides type safety for entity IDs and prevents primitive obsession.
/// </summary>
/// <typeparam name="TValue">The underlying value type (typically int, Guid, or string)</typeparam>
public abstract record StronglyTypedId<TValue>
    where TValue : notnull
{
    public TValue Value { get; }

    protected StronglyTypedId(TValue value)
    {
        Value = value;
    }

    public override string ToString() => Value.ToString() ?? string.Empty;
}

/// <summary>
/// Base record for integer-based strongly-typed identifiers.
/// Includes validation that ID must be greater than zero for existing entities.
/// </summary>
public abstract record StronglyTypedIntId : StronglyTypedId<int>
{
    protected StronglyTypedIntId(int value) : base(value)
    {
    }

    /// <summary>
    /// Validates that the ID value is greater than zero.
    /// </summary>
    protected static void ValidatePositive(int value, string idTypeName)
    {
        if (value <= 0)
            throw new DomainException($"{idTypeName} must be greater than zero");
    }
}
