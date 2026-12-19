using ApiKeyService.Domain.Exceptions;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace ApiKeyService.Domain.Entities;

/// <summary>
/// Represents a mapping between an HTTP endpoint and its required scopes.
/// Used for endpoint-level authorization based on API key scopes.
/// </summary>
public sealed class EndpointScopeMapping : AggregateRoot<EndpointMappingId>, IAuditable
{
    public HttpMethodType HttpMethod { get; private set; } = HttpMethodType.Get;
    public Route Route { get; private set; } = null!;

    private List<Scope> _requiredScopes = new();
    public IReadOnlyList<Scope> RequiredScopes => _requiredScopes.AsReadOnly();

    public bool IsActive { get; private set; }

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private EndpointScopeMapping() { } // EF Core

    public static EndpointScopeMapping Create(
        HttpMethodType httpMethod,
        Route route,
        List<Scope> requiredScopes)
    {
        if (httpMethod == null)
            throw new ApiKeyDomainException("HTTP method is required");
        if (route == null)
            throw new ApiKeyDomainException("Route is required");
        if (requiredScopes == null || !requiredScopes.Any())
            throw new ApiKeyDomainException("At least one required scope is needed");

        var mapping = new EndpointScopeMapping
        {
            Id = EndpointMappingId.Create(),
            HttpMethod = httpMethod,
            Route = route,
            _requiredScopes = requiredScopes.ToList(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        return mapping;
    }

    public void UpdateRequiredScopes(List<Scope> requiredScopes)
    {
        if (requiredScopes == null || !requiredScopes.Any())
            throw new ApiKeyDomainException("At least one required scope is needed");

        _requiredScopes = requiredScopes.ToList();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
