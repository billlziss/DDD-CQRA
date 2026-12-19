using AuthService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace AuthService.Domain.ValueObjects;

/// <summary>
/// Represents the status of a tenant configuration.
/// </summary>
public enum ConfigurationStatusType
{
    Inactive = 0,
    Active = 1
}

/// <summary>
/// Value object representing configuration/tenant status.
/// </summary>
public sealed class ConfigurationStatus : ValueObject
{
    public static readonly ConfigurationStatus Inactive = new(ConfigurationStatusType.Inactive);
    public static readonly ConfigurationStatus Active = new(ConfigurationStatusType.Active);

    public ConfigurationStatusType Value { get; }
    public int IntValue => (int)Value;

    private ConfigurationStatus(ConfigurationStatusType value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a ConfigurationStatus from an integer value. Invalid values default to Inactive.
    /// </summary>
    public static ConfigurationStatus From(int value)
    {
        return value switch
        {
            0 => Inactive,
            1 => Active,
            _ => Inactive // Default to Inactive for invalid values instead of throwing
        };
    }

    public static ConfigurationStatus From(ConfigurationStatusType value)
    {
        return value switch
        {
            ConfigurationStatusType.Inactive => Inactive,
            ConfigurationStatusType.Active => Active,
            _ => throw new AuthDomainException($"Invalid configuration status: {value}")
        };
    }

    public bool IsActive => Value == ConfigurationStatusType.Active;
    public bool IsInactive => Value == ConfigurationStatusType.Inactive;
    public bool CanBeUsed => IsActive;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator int(ConfigurationStatus status) => status.IntValue;
    public static implicit operator ConfigurationStatusType(ConfigurationStatus status) => status.Value;
}

