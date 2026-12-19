using AuthService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace AuthService.Domain.ValueObjects;

/// <summary>
/// Represents the status of a user account.
/// </summary>
public enum UserStatusType
{
    Active = 1,
    Locked = 2,
    Deleted = 3
}

/// <summary>
/// Value object representing user status with behavior.
/// </summary>
public sealed class UserStatus : ValueObject
{
    public static readonly UserStatus Active = new(UserStatusType.Active);
    public static readonly UserStatus Locked = new(UserStatusType.Locked);
    public static readonly UserStatus Deleted = new(UserStatusType.Deleted);

    public UserStatusType Value { get; }
    public int IntValue => (int)Value;

    private UserStatus(UserStatusType value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a UserStatus from an integer value. Invalid values default to Active.
    /// </summary>
    public static UserStatus From(int value)
    {
        return value switch
        {
            1 => Active,
            2 => Locked,
            3 => Deleted,
            _ => Active // Default to Active for invalid values instead of throwing
        };
    }

    public static UserStatus From(UserStatusType value)
    {
        return value switch
        {
            UserStatusType.Active => Active,
            UserStatusType.Locked => Locked,
            UserStatusType.Deleted => Deleted,
            _ => throw new AuthDomainException($"Invalid user status: {value}")
        };
    }

    public bool IsActive => Value == UserStatusType.Active;
    public bool IsLocked => Value == UserStatusType.Locked;
    public bool IsDeleted => Value == UserStatusType.Deleted;
    public bool CanLogin => IsActive;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator int(UserStatus status) => status.IntValue;
    public static implicit operator UserStatusType(UserStatus status) => status.Value;
}

