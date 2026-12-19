using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Value object representing an HTTP method (GET, POST, PUT, DELETE, PATCH).
/// </summary>
public sealed class HttpMethodType : ValueObject
{
    public static readonly HttpMethodType Get = new("GET");
    public static readonly HttpMethodType Post = new("POST");
    public static readonly HttpMethodType Put = new("PUT");
    public static readonly HttpMethodType Delete = new("DELETE");
    public static readonly HttpMethodType Patch = new("PATCH");

    private static readonly HashSet<string> ValidMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "GET", "POST", "PUT", "DELETE", "PATCH"
    };

    public string Value { get; }

    private HttpMethodType(string value)
    {
        Value = value;
    }

    public static HttpMethodType From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ApiKeyDomainException("HTTP method is required");

        var normalized = value.Trim().ToUpperInvariant();

        if (!ValidMethods.Contains(normalized))
            throw new ApiKeyDomainException($"Invalid HTTP method: {value}. Valid methods are: GET, POST, PUT, DELETE, PATCH");

        return normalized switch
        {
            "GET" => Get,
            "POST" => Post,
            "PUT" => Put,
            "DELETE" => Delete,
            "PATCH" => Patch,
            _ => new HttpMethodType(normalized)
        };
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return ValidMethods.Contains(value.Trim());
    }

    public bool IsReadOnly => Value == "GET";
    public bool IsModifying => Value != "GET";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(HttpMethodType method) => method.Value;
}
