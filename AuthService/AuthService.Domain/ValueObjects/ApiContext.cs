using AuthService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace AuthService.Domain.ValueObjects;

/// <summary>
/// Value object representing the API context (parent, child, or dashboard).
/// </summary>
public sealed class ApiContext : ValueObject
{
    public static readonly ApiContext Parent = new("parent");
    public static readonly ApiContext Child = new("child");
    public static readonly ApiContext Dashboard = new("dashboard");

    public string Value { get; }

    private ApiContext(string value)
    {
        Value = value;
    }

    public static ApiContext From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new AuthDomainException("ApiContext is required");

        var normalized = value.Trim().ToLowerInvariant();

        return normalized switch
        {
            "parent" => Parent,
            "child" => Child,
            "dashboard" => Dashboard,
            _ => throw new AuthDomainException("ApiContext must be 'parent', 'child', or 'dashboard'")
        };
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = value.Trim().ToLowerInvariant();
        return normalized == "parent" || normalized == "child" || normalized == "dashboard";
    }

    public bool IsParent => Value == "parent";
    public bool IsChild => Value == "child";
    public bool IsDashboard => Value == "dashboard";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(ApiContext context) => context.Value;
}

