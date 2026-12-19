using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Value object representing an API route pattern with optional parameter placeholders.
/// </summary>
public sealed class Route : ValueObject
{
    public const int MaxLength = 500;

    public string Value { get; }
    public bool HasParameters => Value.Contains('{');

    private Route(string value)
    {
        Value = value;
    }

    public static Route From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ApiKeyDomainException("Route is required");

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength)
            throw new ApiKeyDomainException($"Route cannot exceed {MaxLength} characters");

        // Ensure route starts with /
        if (!normalized.StartsWith('/'))
            normalized = "/" + normalized;

        // Remove trailing slash (unless it's just "/")
        if (normalized.Length > 1 && normalized.EndsWith('/'))
            normalized = normalized.TrimEnd('/');

        ValidateRoute(normalized);

        return new Route(normalized);
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = value.Trim();
        return normalized.Length <= MaxLength;
    }

    /// <summary>
    /// Checks if an actual path matches this route pattern.
    /// </summary>
    public bool Matches(string actualPath)
    {
        if (string.IsNullOrWhiteSpace(actualPath))
            return false;

        var normalizedPath = actualPath.Trim().ToLowerInvariant();

        // Exact match (fast path)
        if (Value.Equals(normalizedPath, StringComparison.OrdinalIgnoreCase))
            return true;

        // Pattern matching for {id}, {param}, etc.
        var patternParts = Value.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var pathParts = normalizedPath.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (patternParts.Length != pathParts.Length)
            return false;

        for (int i = 0; i < patternParts.Length; i++)
        {
            var patternPart = patternParts[i];
            var pathPart = pathParts[i];

            // Parameter placeholder (e.g., {id})
            if (patternPart.StartsWith('{') && patternPart.EndsWith('}'))
                continue; // Match any value

            // Exact match required
            if (!patternPart.Equals(pathPart, StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return true;
    }

    private static void ValidateRoute(string route)
    {
        // Check for balanced braces
        var openBraces = route.Count(c => c == '{');
        var closeBraces = route.Count(c => c == '}');
        if (openBraces != closeBraces)
            throw new ApiKeyDomainException("Route has unbalanced parameter braces");

        // Check for valid characters
        var validChars = "abcdefghijklmnopqrstuvwxyz0123456789-_./{}";
        if (!route.All(c => validChars.Contains(c)))
            throw new ApiKeyDomainException("Route contains invalid characters");

        // Check for empty segments
        if (route.Contains("//"))
            throw new ApiKeyDomainException("Route cannot have empty path segments");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Route route) => route.Value;
}
