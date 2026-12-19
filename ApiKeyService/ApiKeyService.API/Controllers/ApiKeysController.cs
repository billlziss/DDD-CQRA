using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Models.ApiKey;
using ApiKeyService.Application.Models.Auth;
using ApiKeyService.Application.Queries;
using Datum.Shared.Api;
using ApiKeyService.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

/// <summary>
/// Controller for managing API keys.
/// Provides endpoints for creating, reading, updating, and deleting API keys.
/// </summary>
[Route("api/v1/apikeys")]
[Authorize]
public sealed class ApiKeysController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserContextService _userContext;

    /// <summary>
    /// Initializes a new instance of the ApiKeysController class.
    /// </summary>
    /// <param name="mediator">MediatR mediator for sending commands and queries</param>
    /// <param name="userContext">Service for accessing current user context</param>
    public ApiKeysController(IMediator mediator, IUserContextService userContext)
    {
        _mediator = mediator;
        _userContext = userContext;
    }

    /// <summary>
    /// Creates a new API key for the current user.
    /// </summary>
    /// <param name="request">API key creation request</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created API key with ID and plaintext key (shown only once)</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ApiKeyCreatedResult>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ApiKeyCreateRequestModel request, CancellationToken ct)
    {
        var command = new CreateApiKeyCommand(_userContext.GetUserId(), _userContext.GetUserName(), request);
        var result = await _mediator.Send(command, ct);
        return ToApiCreatedResponse(result, nameof(GetById), new { id = result.Value?.Id }, "API key created successfully. Use GET /api/v1/apikeys/{id} for full metadata.");
    }

    /// <summary>
    /// Gets all API keys for the current user.
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of API keys (without plaintext keys)</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ApiKeyMetadataResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var query = new GetApiKeysByUserIdQuery(_userContext.GetUserId());
        return ToApiResponse(await _mediator.Send(query, ct));
    }

    /// <summary>
    /// Gets an API key by ID.
    /// </summary>
    /// <param name="id">API key ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>API key metadata (without plaintext key)</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ApiKeyMetadataResponseModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var query = new GetApiKeyByIdQuery(id, _userContext.GetUserId());
        return ToApiResponse(await _mediator.Send(query, ct));
    }

    /// <summary>
    /// Revokes an API key (makes it unusable).
    /// </summary>
    /// <param name="id">API key ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success message</returns>
    [HttpPost("{id:int}/revoke")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Revoke(int id, CancellationToken ct)
    {
        var command = new RevokeApiKeyCommand(id, _userContext.GetUserId(), _userContext.GetUserName());
        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result, "API key revoked successfully");
    }

    /// <summary>
    /// Rotates (regenerates) an API key.
    /// Returns the new API key ID and plaintext key (shown only once).
    /// </summary>
    /// <param name="id">API key ID</param>
    /// <param name="request">Rotation options</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>New API key ID and plaintext key</returns>
    [HttpPost("{id:int}/rotate")]
    [ProducesResponseType(typeof(ApiResponse<ApiKeyCreatedResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Rotate(int id, [FromBody] ApiKeyRotateRequestModel request, CancellationToken ct)
    {
        var command = new RotateApiKeyCommand(id, _userContext.GetUserId(), _userContext.GetUserName(), request.ImmediateRevoke);
        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result, "API key rotated successfully. Use GET /api/v1/apikeys/{id} for full metadata.");
    }

    /// <summary>
    /// Deletes an API key permanently.
    /// </summary>
    /// <param name="id">API key ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success message</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var command = new DeleteApiKeyCommand(id, _userContext.GetUserId());
        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result, "API key deleted successfully");
    }

    /// <summary>
    /// Validates an API key and returns its information.
    /// This endpoint is public and does not require authentication.
    /// API key must be provided via header (X-API-Key or Authorization: ApiKey ...).
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>API key validation result if valid, or error if invalid</returns>
    [HttpPost("validate")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ApiKeyValidationResponseModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Validate(CancellationToken ct)
    {
        // Extract API key from headers (same logic as ApiKeyAuthenticationHandler)
        var apiKey = ExtractApiKeyFromHeaders();

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return ApiError(
                "API key is required. Provide it via X-API-Key header or Authorization: ApiKey ... header.",
                ResultErrorType.Validation);
        }

        var query = new ValidateApiKeyQuery(apiKey);
        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }

        if (!result.Value!.IsValid)
        {
            return ApiError(
                result.Value.ErrorMessage ?? "Invalid API key",
                ResultErrorType.Unauthorized);
        }

        // Return 200 OK with validation result
        return ApiOk(result.Value, "API key is valid");
    }

    /// <summary>
    /// Validates an API key request (API key + HTTP method + route) and checks scope access.
    /// This endpoint is public and does not require authentication.
    /// Used by other microservices to validate API key requests with scope checking.
    /// Request body is limited to 64 KB to prevent oversized payload abuse.
    /// </summary>
    /// <param name="request">Validation request containing API key, HTTP method, and route</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Request validation result including scope access information</returns>
    [HttpPost("validate-request")]
    [AllowAnonymous]
    [RequestSizeLimit(65_536)] // 64 KB - prevents oversized/malformed payload abuse
    [ProducesResponseType(typeof(ApiResponse<AuthValidationResponseModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ValidateRequest([FromBody] ValidateRequestModel request, CancellationToken ct)
    {
        var query = new ValidateRequestQuery(request.ApiKey, request.HttpMethod, request.Route);
        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            return ApiError(result.Error ?? "Validation failed", result.ErrorType ?? ResultErrorType.Validation);
        }

        if (!result.Value!.IsValid)
        {
            return ApiError(result.Value.ErrorMessage ?? "Invalid API key", ResultErrorType.Unauthorized);
        }

        if (!result.Value.HasAccess)
        {
            var errors = new List<ApiError>
            {
                new ApiError("scopes", "InsufficientScopes", result.Value.ErrorMessage ?? "Insufficient scopes")
            };
            return ApiError("Insufficient scopes for this endpoint", ResultErrorType.Forbidden, errors);
        }

        return ApiOk(result.Value, "Request validated successfully");
    }

    /// <summary>
    /// Extracts API key from request headers.
    /// Supports the same formats as ApiKeyAuthenticationHandler:
    /// 1. X-API-Key header
    /// 2. Authorization: ApiKey ... header
    /// </summary>
    private string? ExtractApiKeyFromHeaders()
    {
        const string ApiKeyHeaderName = "X-API-Key";
        const string AuthorizationHeaderName = "Authorization";
        const string ApiKeySchemePrefix = "ApiKey ";

        // Try X-API-Key header first
        if (Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKeyHeaderValue))
        {
            var apiKey = apiKeyHeaderValue.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                return apiKey;
            }
        }

        // Try Authorization header with ApiKey scheme
        if (Request.Headers.TryGetValue(AuthorizationHeaderName, out var authHeaderValue))
        {
            var authHeader = authHeaderValue.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader) &&
                authHeader.StartsWith(ApiKeySchemePrefix, StringComparison.OrdinalIgnoreCase))
            {
                return authHeader.Substring(ApiKeySchemePrefix.Length).Trim();
            }
        }

        return null;
    }
}
