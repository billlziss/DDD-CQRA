using ApiKeyService.Domain.Exceptions;
using Datum.Shared.Domain.Abstractions;

namespace ApiKeyService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for endpoint scope mappings.
/// </summary>
public sealed record EndpointMappingId : StronglyTypedIntId
{
    private EndpointMappingId(int value) : base(value)
    {
    }

    /// <summary>
    /// Creates an EndpointMappingId from an integer value.
    /// </summary>
    public static EndpointMappingId From(int value)
    {
        if (value <= 0)
            throw new ApiKeyDomainException("Endpoint Mapping ID must be greater than zero");
        return new EndpointMappingId(value);
    }

    /// <summary>
    /// Creates a new EndpointMappingId placeholder for database-assigned IDs.
    /// </summary>
    public static EndpointMappingId Create() => new EndpointMappingId(0);
}
