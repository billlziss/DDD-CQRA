using Datum.Shared.Api.Authentication;
using ApiKeyService.Application.Services;
using ApiKeyService.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiKeyService.API.Authorization;

/// <summary>
/// Authorization handler that enforces dynamic scope requirements for API key authentication.
/// </summary>
public class DynamicScopeAuthorizationHandler : AuthorizationHandler<DynamicScopeRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IEndpointScopeMappingService _scopeMappingService;
    private readonly ILogger<DynamicScopeAuthorizationHandler> _logger;

    private const string ScopeClaimType = "scope";

    public DynamicScopeAuthorizationHandler(
        IHttpContextAccessor httpContextAccessor,
        IEndpointScopeMappingService scopeMappingService,
        ILogger<DynamicScopeAuthorizationHandler> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _scopeMappingService = scopeMappingService;
        _logger = logger;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        DynamicScopeRequirement requirement)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            _logger.LogWarning("[ScopeAuth] No HttpContext available");
            return; // Don't succeed or fail - let other handlers decide
        }

        // Check if this is an API key authenticated request
        var isApiKeyAuth = context.User.Identities.Any(i =>
            i.IsAuthenticated &&
            string.Equals(i.AuthenticationType, ApiKeyAuthenticationOptions.DefaultScheme, StringComparison.OrdinalIgnoreCase));

        if (!isApiKeyAuth)
        {
            // Not API key auth (e.g., JWT Bearer) - succeed without scope check
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("[ScopeAuth] Non-API-key authentication, bypassing scope check");
            }
            context.Succeed(requirement);
            return;
        }

        // Get endpoint info
        var httpMethod = httpContext.Request.Method;
        var path = httpContext.Request.Path.Value ?? string.Empty;

        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("[ScopeAuth] API Key request: {HttpMethod} {Path}", httpMethod, path);
        }

        // Get required scopes from service
        // NOTE: Caching is handled at repository layer (CachedEndpointScopeMappingRepository)
        // This ensures cache invalidation on CRUD operations propagates correctly
        var requiredScopes = await _scopeMappingService.GetRequiredScopesAsync(httpMethod, path);

        if (requiredScopes == null || !requiredScopes.Any())
        {
            // No scope requirement configured for this endpoint - DENY access (fail-closed)
            // All API key authenticated endpoints must have explicit scope mappings
            _logger.LogWarning(
                "[ScopeAuth] ACCESS DENIED - No scope mapping configured for {HttpMethod} {Path}. " +
                "All API key endpoints must have explicit scope mappings.",
                httpMethod, path);
            // Don't call context.Succeed() - authorization fails by default
            return;
        }

        // Get user's scopes from claims
        var userScopes = GetUserScopes(context);

        // Use centralized domain logic for scope matching
        var hasRequiredScope = Scope.AnySatisfiesAny(userScopes, requiredScopes);

        if (hasRequiredScope)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("[ScopeAuth] ACCESS GRANTED for {Path}", path);
            }
            context.Succeed(requirement);
        }
        else
        {
            // Log denial at Warning level for security auditing
            _logger.LogWarning(
                "[ScopeAuth] ACCESS DENIED. Required: {@RequiredScopes}, User has: {@UserScopes}, Path: {Path}",
                requiredScopes,
                userScopes,
                path);
            // In .NET 5+, we just don't call Succeed() - the requirement fails by default
            // The authorization middleware will return 403
        }
    }

    private static List<string> GetUserScopes(AuthorizationHandlerContext context)
    {
        return context.User.Claims
            .Where(c => c.Type == ScopeClaimType)
            .Select(c => c.Value)
            .ToList();
    }
}

