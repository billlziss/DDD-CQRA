using ApiKeyService.Application.Models.ApiKey;
using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class CreateApiKeyCommandHandler : IRequestHandler<CreateApiKeyCommand, Result<ApiKeyCreatedResult>>
{
    private readonly IApiKeyRepository _repository;
    private readonly IApiKeyHashingService _hashingService;
    private readonly IScopeValidationService _scopeValidationService;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<CreateApiKeyCommandHandler> _logger;

    public CreateApiKeyCommandHandler(
        IApiKeyRepository repository,
        IApiKeyHashingService hashingService,
        IScopeValidationService scopeValidationService,
        ISaveChanges saveChanges,
        ILogger<CreateApiKeyCommandHandler> logger)
    {
        _repository = repository;
        _hashingService = hashingService;
        _scopeValidationService = scopeValidationService;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<ApiKeyCreatedResult>> Handle(CreateApiKeyCommand request, CancellationToken ct)
    {
        // Validate that scopes exist in scope definitions
        var invalidScopes = await _scopeValidationService.ValidateScopesAsync(request.Request.Scopes, ct);
        if (invalidScopes.Any())
        {
            return Result<ApiKeyCreatedResult>.Failure(
                $"Invalid scopes: {string.Join(", ", invalidScopes)}. Use GET /api/v1/scopes to see available scopes.");
        }

        // Generate secure key and hash
        var plaintextKey = _hashingService.GenerateSecureKey();
        var keyHash = await _hashingService.GetOrComputeHashAsync(plaintextKey, ct);

        // Create domain entity (validation happens in domain)
        var userId = UserId.From(request.UserId);
        var scopes = request.Request.Scopes.Select(s => Scope.From(s)).ToList();

        var apiKey = ApiKey.Create(
            userId: userId,
            label: request.Request.Label,
            keyHash: keyHash,
            scopes: scopes,
            createdBy: request.CreatedBy,
            expiresAt: request.Request.ExpiresAt
        );

        // Save to database
        var savedApiKey = await _repository.InsertAsync(apiKey, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("API key created: Key {ApiKeyId}, User {UserId}, Label {Label}",
            savedApiKey.Id.Value, request.UserId, request.Request.Label);

        // Return minimal result per CQRS - just ID and PlaintextKey
        return Result<ApiKeyCreatedResult>.Success(new ApiKeyCreatedResult(savedApiKey.Id.Value, plaintextKey));
    }
}
