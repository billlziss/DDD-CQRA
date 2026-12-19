using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class ValidateRequestQueryHandler : IRequestHandler<ValidateRequestQuery, Result<AuthValidationResponseModel>>
{
    private readonly IApiKeyValidationService _validationService;
    private readonly IEndpointScopeMappingRepository _endpointMappingRepository;
    private readonly IScopeValidationService _scopeValidationService;
    private readonly ILogger<ValidateRequestQueryHandler> _logger;

    public ValidateRequestQueryHandler(
        IApiKeyValidationService validationService,
        IEndpointScopeMappingRepository endpointMappingRepository,
        IScopeValidationService scopeValidationService,
        ILogger<ValidateRequestQueryHandler> logger)
    {
        _validationService = validationService;
        _endpointMappingRepository = endpointMappingRepository;
        _scopeValidationService = scopeValidationService;
        _logger = logger;
    }

    public async Task<Result<AuthValidationResponseModel>> Handle(ValidateRequestQuery request, CancellationToken ct)
    {
        // 1. Validate API key
        var keyResult = await _validationService.ValidateAsync(request.ApiKey, ct);

        if (!keyResult.IsSuccess)
        {
            return Result<AuthValidationResponseModel>.Failure(keyResult.Error!, keyResult.ErrorType ?? ResultErrorType.Validation);
        }

        var keyValidation = keyResult.Value!;

        // 2. Check endpoint access
        var endpointMapping = await _endpointMappingRepository.GetByRouteAsync(
            request.HttpMethod.ToUpper(),
            request.Route.ToLower(),
            ct);

        // Fail-closed: If no mapping exists, deny access (matches DynamicScopeAuthorizationHandler behavior)
        // All API key authenticated endpoints must have explicit scope mappings
        if (endpointMapping == null || !endpointMapping.IsActive)
        {
            _logger.LogWarning(
                "Access denied: No active scope mapping configured for {HttpMethod} {Route}. " +
                "All API key endpoints must have explicit scope mappings.",
                request.HttpMethod, request.Route);

            return Result<AuthValidationResponseModel>.Success(new AuthValidationResponseModel(
                IsValid: true,
                HasAccess: false,
                UserId: keyValidation.UserId,
                KeyScopes: keyValidation.Scopes ?? new List<string>(),
                RequiredScopes: new List<string>(),
                ErrorMessage: "No scope mapping configured for this endpoint"
            ));
        }

        var requiredScopes = endpointMapping.RequiredScopes.Select(s => s.Value).ToList();

        // Check if key has required scopes
        var hasAccess = await _scopeValidationService.HasRequiredScopesAsync(
            keyValidation.Scopes ?? new List<string>(),
            requiredScopes,
            ct);

        if (!hasAccess)
        {
            _logger.LogWarning(
                "Access denied: Key {ApiKeyId} missing required scopes",
                keyValidation.ApiKeyId);

            return Result<AuthValidationResponseModel>.Success(new AuthValidationResponseModel(
                IsValid: true,
                HasAccess: false,
                UserId: keyValidation.UserId,
                KeyScopes: keyValidation.Scopes ?? new List<string>(),
                RequiredScopes: requiredScopes,
                ErrorMessage: "Insufficient scopes"
            ));
        }

        return Result<AuthValidationResponseModel>.Success(new AuthValidationResponseModel(
            IsValid: true,
            HasAccess: true,
            UserId: keyValidation.UserId,
            KeyScopes: keyValidation.Scopes ?? new List<string>(),
            RequiredScopes: requiredScopes,
            ErrorMessage: null
        ));
    }
}
