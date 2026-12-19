using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class UpdateEndpointMappingCommandHandler : IRequestHandler<UpdateEndpointMappingCommand, Result<Unit>>
{
    private readonly IEndpointScopeMappingRepository _repository;
    private readonly IScopeValidationService _scopeValidationService;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<UpdateEndpointMappingCommandHandler> _logger;

    public UpdateEndpointMappingCommandHandler(
        IEndpointScopeMappingRepository repository,
        IScopeValidationService scopeValidationService,
        ISaveChanges saveChanges,
        ILogger<UpdateEndpointMappingCommandHandler> logger)
    {
        _repository = repository;
        _scopeValidationService = scopeValidationService;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<Unit>> Handle(UpdateEndpointMappingCommand request, CancellationToken ct)
    {
        var mappingId = EndpointMappingId.From(request.MappingId);
        var mapping = await _repository.GetByIdAsync(mappingId, ct);

        if (mapping == null)
        {
            return Result<Unit>.NotFound(
                $"Endpoint mapping with ID {request.MappingId} does not exist");
        }

        // Validate scopes
        var invalidScopes = await _scopeValidationService.ValidateScopesAsync(request.RequiredScopes, ct);
        if (invalidScopes.Any())
        {
            return Result<Unit>.Failure(
                $"Invalid scopes: {string.Join(", ", invalidScopes)}");
        }

        // Update mapping
        var scopes = request.RequiredScopes.Select(s => Scope.From(s)).ToList();
        mapping.UpdateRequiredScopes(scopes);
        await _repository.UpdateAsync(mapping, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Endpoint mapping updated: {MappingId}", request.MappingId);

        // Return Unit per CQRS - command succeeded with no data
        return Result<Unit>.Success(Unit.Value);
    }
}
