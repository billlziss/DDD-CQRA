using ApiKeyService.Application.Models.ApiKey;
using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class RotateApiKeyCommandHandler : IRequestHandler<RotateApiKeyCommand, Result<ApiKeyCreatedResult>>
{
    private readonly IApiKeyAuthorizationService _authorizationService;
    private readonly IApiKeyRepository _repository;
    private readonly IApiKeyHashingService _hashingService;
    private readonly ISaveChanges _saveChanges;
    private readonly IApiKeyValidationCache _validationCache;
    private readonly ILogger<RotateApiKeyCommandHandler> _logger;

    public RotateApiKeyCommandHandler(
        IApiKeyAuthorizationService authorizationService,
        IApiKeyRepository repository,
        IApiKeyHashingService hashingService,
        ISaveChanges saveChanges,
        IApiKeyValidationCache validationCache,
        ILogger<RotateApiKeyCommandHandler> logger)
    {
        _authorizationService = authorizationService;
        _repository = repository;
        _hashingService = hashingService;
        _saveChanges = saveChanges;
        _validationCache = validationCache;
        _logger = logger;
    }

    public async Task<Result<ApiKeyCreatedResult>> Handle(RotateApiKeyCommand request, CancellationToken ct)
    {
        var authResult = await _authorizationService.AuthorizeAccessAsync(
            request.ApiKeyId, request.UserId, "rotate", ct);

        if (!authResult.IsSuccess)
        {
            return Result<ApiKeyCreatedResult>.Failure(authResult.Error!, authResult.ErrorType!.Value);
        }

        var existingApiKey = authResult.Value!;

        // Generate new key
        var plaintextKey = _hashingService.GenerateSecureKey();
        var keyHash = await _hashingService.GetOrComputeHashAsync(plaintextKey, ct);

        // Create new API key as rotation - preserves expiration date even if expired
        // This allows rotating expired keys to extend their lifetime with a new key value
        var newApiKey = ApiKey.CreateFromRotation(
            existingKey: existingApiKey,
            newKeyHash: keyHash,
            rotatedBy: request.RotatedBy
        );

        var savedApiKey = await _repository.InsertAsync(newApiKey, ct);

        // Revoke old key if requested
        if (request.ImmediateRevoke)
        {
            // Invalidate cache before revoke to ensure the old key cannot be used
            _validationCache.InvalidateByApiKeyId(request.ApiKeyId);

            existingApiKey.Revoke(request.RotatedBy);
            await _repository.UpdateAsync(existingApiKey, ct);
        }

        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("API key rotated: Old Key {OldApiKeyId}, New Key {NewApiKeyId}",
            request.ApiKeyId, savedApiKey.Id.Value);

        // Return minimal result per CQRS - just ID and PlaintextKey
        return Result<ApiKeyCreatedResult>.Success(new ApiKeyCreatedResult(savedApiKey.Id.Value, plaintextKey));
    }
}
