using ApiKeyService.Application.Commands.ScopeAction;
using ApiKeyService.Domain.Interfaces;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class CreateScopeActionCommandHandler : IRequestHandler<CreateScopeActionCommand, Result<int>>
{
    private readonly IScopeActionRepository _repository;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<CreateScopeActionCommandHandler> _logger;

    public CreateScopeActionCommandHandler(
        IScopeActionRepository repository,
        ISaveChanges saveChanges,
        ILogger<CreateScopeActionCommandHandler> logger)
    {
        _repository = repository;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<int>> Handle(CreateScopeActionCommand request, CancellationToken ct)
    {
        // Check if action code already exists
        var existing = await _repository.GetByCodeAsync(request.Code, ct);
        if (existing != null)
        {
            return Result<int>.Conflict(
                $"Scope action with code '{request.Code}' already exists");
        }

        // Create scope action
        var action = Domain.Entities.ScopeAction.Create(
            request.Code,
            request.Name,
            request.Description,
            request.DisplayOrder);

        var savedAction = await _repository.InsertAsync(action, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Scope action created: {Code}", request.Code);

        // Return just the ID per CQRS
        return Result<int>.Success(savedAction.Id.Value);
    }
}
