using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Services;

public sealed class ApiKeyAuthorizationService : IApiKeyAuthorizationService
{
    private readonly IApiKeyRepository _repository;
    private readonly ILogger<ApiKeyAuthorizationService> _logger;

    private static readonly HashSet<string> ValidOperations = new(StringComparer.OrdinalIgnoreCase)
    {
        "view", "delete", "revoke", "rotate", "update"
    };

    public ApiKeyAuthorizationService(
        IApiKeyRepository repository,
        ILogger<ApiKeyAuthorizationService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<ApiKey>> AuthorizeAccessAsync(
        int apiKeyId,
        int userId,
        string operation,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(operation) || !ValidOperations.Contains(operation))
        {
            _logger.LogWarning("Invalid operation attempted: {Operation}", operation);
            return Result<ApiKey>.Failure("Invalid operation", ResultErrorType.Validation);
        }

        var id = ApiKeyId.From(apiKeyId);
        var apiKey = await _repository.GetByIdAsync(id, ct);

        if (apiKey is null)
        {
            return Result<ApiKey>.NotFound("API key not found");
        }

        if (apiKey.UserId.Value != userId)
        {
            _logger.LogWarning(
                "Unauthorized access attempt: User {UserId} tried to {Operation} API key {ApiKeyId}",
                userId, operation, apiKeyId);
            return Result<ApiKey>.Forbidden("Access denied");
        }

        return Result<ApiKey>.Success(apiKey);
    }
}
