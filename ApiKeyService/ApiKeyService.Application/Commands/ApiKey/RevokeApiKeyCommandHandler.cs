using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class RevokeApiKeyCommandHandler : IRequestHandler<RevokeApiKeyCommand, Result<Unit>>
{
    private readonly IApiKeyAuthorizationService _authorizationService;
    private readonly IApiKeyRepository _repository;
    private readonly ISaveChanges _saveChanges;
    private readonly IApiKeyValidationCache _validationCache;
    private readonly ILogger<RevokeApiKeyCommandHandler> _logger;

    public RevokeApiKeyCommandHandler(
        IApiKeyAuthorizationService authorizationService,
        IApiKeyRepository repository,
        ISaveChanges saveChanges,
        IApiKeyValidationCache validationCache,
        ILogger<RevokeApiKeyCommandHandler> logger)
    {
        _authorizationService = authorizationService;
        _repository = repository;
        _saveChanges = saveChanges;
        _validationCache = validationCache;
        _logger = logger;
    }

    public async Task<Result<Unit>> Handle(RevokeApiKeyCommand request, CancellationToken ct)
    {
        var authResult = await _authorizationService.AuthorizeAccessAsync(
            request.ApiKeyId, request.UserId, "revoke", ct);

        if (!authResult.IsSuccess)
        {
            return Result<Unit>.Failure(authResult.Error!, authResult.ErrorType!.Value);
        }

        var apiKey = authResult.Value!;

        if (apiKey.IsRevoked)
        {
            _logger.LogWarning("Attempted to revoke already revoked API key: {ApiKeyId}", request.ApiKeyId);
            return Result<Unit>.Success(Unit.Value);
        }

        apiKey.Revoke(request.RevokedBy);
        await _repository.UpdateAsync(apiKey, ct);

        // Defensive cache invalidation: invalidate BEFORE SaveChangesAsync to ensure
        // the key is removed from cache even if domain event dispatch fails.
        // The domain event handler will also invalidate, but this provides a safety net.
        _validationCache.InvalidateByApiKeyId(request.ApiKeyId);

        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("API key revoked: Key {ApiKeyId}, RevokedBy {RevokedBy}", request.ApiKeyId, request.RevokedBy);

        return Result<Unit>.Success(Unit.Value);
    }
}
