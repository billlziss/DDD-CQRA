using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class DeleteApiKeyCommandHandler : IRequestHandler<DeleteApiKeyCommand, Result<Unit>>
{
    private readonly IApiKeyAuthorizationService _authorizationService;
    private readonly IApiKeyRepository _repository;
    private readonly ISaveChanges _saveChanges;
    private readonly IApiKeyValidationCache _validationCache;
    private readonly ILogger<DeleteApiKeyCommandHandler> _logger;

    public DeleteApiKeyCommandHandler(
        IApiKeyAuthorizationService authorizationService,
        IApiKeyRepository repository,
        ISaveChanges saveChanges,
        IApiKeyValidationCache validationCache,
        ILogger<DeleteApiKeyCommandHandler> logger)
    {
        _authorizationService = authorizationService;
        _repository = repository;
        _saveChanges = saveChanges;
        _validationCache = validationCache;
        _logger = logger;
    }

    public async Task<Result<Unit>> Handle(DeleteApiKeyCommand request, CancellationToken ct)
    {
        var authResult = await _authorizationService.AuthorizeAccessAsync(
            request.ApiKeyId, request.UserId, "delete", ct);

        if (!authResult.IsSuccess)
        {
            return Result<Unit>.Failure(authResult.Error!, authResult.ErrorType!.Value);
        }

        var apiKey = authResult.Value!;

        // Invalidate cache before delete to ensure the key cannot be used
        _validationCache.InvalidateByApiKeyId(request.ApiKeyId);

        await _repository.DeleteAsync(apiKey, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("API key deleted: Key {ApiKeyId}", request.ApiKeyId);

        return Result<Unit>.Success(Unit.Value);
    }
}
