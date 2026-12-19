using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for API keys.
/// </summary>
public sealed record ApiKeyId : StronglyTypedIntId
{
    private ApiKeyId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates an ApiKeyId from an integer value.
    /// </summary>
    public static ApiKeyId From(int value)
    {
        if (value <= 0)
            throw new ApiKeyDomainException("API Key ID must be greater than zero");
        return new ApiKeyId(value);
    }

    /// <summary>
    /// Creates a new ApiKeyId placeholder for database-assigned IDs.
    /// </summary>
    public static ApiKeyId Create() => new ApiKeyId(0);
}
