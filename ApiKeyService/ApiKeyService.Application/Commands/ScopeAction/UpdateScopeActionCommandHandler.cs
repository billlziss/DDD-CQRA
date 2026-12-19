using ApiKeyService.Application.Commands.ScopeAction;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class UpdateScopeActionCommandHandler : IRequestHandler<UpdateScopeActionCommand, Result<Unit>>
{
    private readonly IScopeActionRepository _repository;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<UpdateScopeActionCommandHandler> _logger;

    public UpdateScopeActionCommandHandler(
        IScopeActionRepository repository,
        ISaveChanges saveChanges,
        ILogger<UpdateScopeActionCommandHandler> logger)
    {
        _repository = repository;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<Unit>> Handle(UpdateScopeActionCommand request, CancellationToken ct)
    {
        var action = await _repository.GetByIdAsync(ScopeActionId.From(request.Id), ct);
        if (action == null)
        {
            return Result<Unit>.NotFound(
                $"Scope action with ID {request.Id} not found");
        }

        action.Update(request.Name, request.Description, request.DisplayOrder);

        await _repository.UpdateAsync(action, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Scope action updated: {Id}", request.Id);

        // Return Unit per CQRS - command succeeded with no data
        return Result<Unit>.Success(Unit.Value);
    }
}
