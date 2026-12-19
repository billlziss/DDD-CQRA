using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Value object representing a scope (permission) in the format "action:resource".
/// Examples: "read:properties", "write:users", "admin:*"
/// </summary>
public sealed class Scope : ValueObject
{
    public const int MaxLength = 100;
    public const char Separator = ':';

    public string Value { get; }
    public string Action { get; }
    public string Resource { get; }
    public bool IsWildcard => Resource == "*";

    private Scope(string value, string action, string resource)
    {
        Value = value;
        Action = action;
        Resource = resource;
    }

    public static Scope From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ScopeDomainException("Scope is required");

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength)
            throw new ScopeDomainException($"Scope cannot exceed {MaxLength} characters");

        var parts = normalized.Split(Separator);
        if (parts.Length != 2)
            throw new ScopeDomainException("Scope must be in format 'action:resource'");

        var action = parts[0];
        var resource = parts[1];

        if (string.IsNullOrWhiteSpace(action))
            throw new ScopeDomainException("Scope action part is required");
        if (string.IsNullOrWhiteSpace(resource))
            throw new ScopeDomainException("Scope resource part is required");

        ValidateCode(action, "action");
        ValidateCode(resource, "resource");

        return new Scope(normalized, action, resource);
    }

    public static Scope Create(string action, string resource)
    {
        if (string.IsNullOrWhiteSpace(action))
            throw new ScopeDomainException("Scope action is required");
        if (string.IsNullOrWhiteSpace(resource))
            throw new ScopeDomainException("Scope resource is required");

        var normalizedAction = action.Trim().ToLowerInvariant();
        var normalizedResource = resource.Trim().ToLowerInvariant();

        ValidateCode(normalizedAction, "action");
        ValidateCode(normalizedResource, "resource");

        var value = $"{normalizedAction}{Separator}{normalizedResource}";
        return new Scope(value, normalizedAction, normalizedResource);
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = value.Trim();
        if (normalized.Length > MaxLength)
            return false;

        var parts = normalized.Split(Separator);
        if (parts.Length != 2)
            return false;

        return !string.IsNullOrWhiteSpace(parts[0]) && !string.IsNullOrWhiteSpace(parts[1]);
    }

    /// <summary>
    /// Checks if this scope satisfies a required scope (exact match, admin wildcards, resource admin, action wildcards).
    /// </summary>
    public bool Satisfies(Scope required)
    {
        // Rule 1: Exact match
        if (Value == required.Value)
            return true;

        // Rule 2: Admin wildcard bypasses all
        if (Action == "admin" && Resource == "*")
            return true;

        // Rule 3: Resource admin - "admin:properties" satisfies any action on "properties"
        if (Action == "admin" && Resource == required.Resource)
            return true;

        // Rule 4: Action wildcard - "read:*" satisfies any resource for "read" action
        if (Action == required.Action && IsWildcard)
            return true;

        return false;
    }

    /// <summary>
    /// Checks if this scope satisfies a required scope string.
    /// </summary>
    public bool Satisfies(string requiredScope)
    {
        if (!IsValid(requiredScope))
            return false;

        return Satisfies(From(requiredScope));
    }

    /// <summary>
    /// Checks if any scope in the collection satisfies this required scope.
    /// </summary>
    public static bool AnySatisfies(IEnumerable<Scope> availableScopes, Scope required)
    {
        return availableScopes.Any(s => s.Satisfies(required));
    }

    /// <summary>
    /// Checks if any scope in the collection satisfies the required scope string.
    /// </summary>
    public static bool AnySatisfies(IEnumerable<string> availableScopes, string required)
    {
        if (!IsValid(required))
            return false;

        var requiredScope = From(required);
        return availableScopes
            .Where(IsValid)
            .Select(From)
            .Any(s => s.Satisfies(requiredScope));
    }

    /// <summary>
    /// Checks if any scope in the collection satisfies any of the required scopes.
    /// </summary>
    public static bool AnySatisfiesAny(IEnumerable<string> availableScopes, IEnumerable<string> requiredScopes)
    {
        var available = availableScopes.Where(IsValid).Select(From).ToList();
        var required = requiredScopes.Where(IsValid).Select(From).ToList();

        // No requirements = allow
        if (!required.Any())
            return true;

        // No available scopes = deny
        if (!available.Any())
            return false;

        // Check if any available scope satisfies any required scope
        return required.Any(req => available.Any(avail => avail.Satisfies(req)));
    }

    private static void ValidateCode(string code, string partName)
    {
        // Allow wildcard '*' for resource
        if (code == "*")
            return;

        if (!code.All(c => char.IsLetterOrDigit(c) || c == '_'))
            throw new ScopeDomainException($"Scope {partName} can only contain letters, numbers, and underscores");

        if (code.Length > 50)
            throw new ScopeDomainException($"Scope {partName} cannot exceed 50 characters");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Scope scope) => scope.Value;
}
