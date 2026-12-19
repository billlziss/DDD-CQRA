using ConfigurationService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ConfigurationService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for tenant configurations.
/// Used for multi-tenant support to identify tenant/configuration context.
/// </summary>
public sealed record ConfigurationId : StronglyTypedIntId
{
    private ConfigurationId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates a ConfigurationId from an integer value.
    /// </summary>
    public static ConfigurationId From(int value)
    {
        if (value <= 0)
            throw new ConfigurationDomainException("Configuration ID must be greater than zero");
        return new ConfigurationId(value);
    }

    /// <summary>
    /// Creates a ConfigurationId from a nullable integer value. Returns null if null or zero.
    /// </summary>
    public static ConfigurationId? FromNullable(int? value)
    {
        if (!value.HasValue || value.Value <= 0)
            return null;
        return new ConfigurationId(value.Value);
    }

    /// <summary>
    /// Creates a new ConfigurationId placeholder for database-assigned IDs.
    /// </summary>
    public static ConfigurationId Create() => new ConfigurationId(0);

    public static implicit operator int(ConfigurationId id) => id.Value;
}
