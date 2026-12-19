using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class CreateScopeDefinitionCommandHandler : IRequestHandler<CreateScopeDefinitionCommand, Result<int>>
{
    private readonly IScopeDefinitionRepository _scopeRepository;
    private readonly IScopeActionRepository _actionRepository;
    private readonly IScopeResourceRepository _resourceRepository;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<CreateScopeDefinitionCommandHandler> _logger;

    public CreateScopeDefinitionCommandHandler(
        IScopeDefinitionRepository scopeRepository,
        IScopeActionRepository actionRepository,
        IScopeResourceRepository resourceRepository,
        ISaveChanges saveChanges,
        ILogger<CreateScopeDefinitionCommandHandler> logger)
    {
        _scopeRepository = scopeRepository;
        _actionRepository = actionRepository;
        _resourceRepository = resourceRepository;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<int>> Handle(CreateScopeDefinitionCommand request, CancellationToken ct)
    {
        // Get action
        var action = await _actionRepository.GetByIdAsync(ScopeActionId.From(request.ActionId), ct);
        if (action == null)
        {
            return Result<int>.NotFound(
                $"Scope action with ID {request.ActionId} not found");
        }

        // Get resource
        var resource = await _resourceRepository.GetByIdAsync(ScopeResourceId.From(request.ResourceId), ct);
        if (resource == null)
        {
            return Result<int>.NotFound(
                $"Scope resource with ID {request.ResourceId} not found");
        }

        // Compute scope string
        var scopeString = $"{action.Code}:{resource.Code}";

        // Check if scope already exists
        var existing = await _scopeRepository.GetByScopeStringAsync(scopeString, ct);
        if (existing != null)
        {
            return Result<int>.Conflict(
                $"Scope '{scopeString}' already exists");
        }

        // Create scope definition
        var scope = ScopeDefinition.Create(
            action.Id,
            resource.Id,
            action.Code,
            resource.Code,
            request.Description);

        var savedScope = await _scopeRepository.InsertAsync(scope, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Scope definition created: {ScopeString}", scopeString);

        // Return just the ID per CQRS
        return Result<int>.Success(savedScope.Id.Value);
    }
}
