using ApiKeyService.Application.Commands.ScopeResource;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class UpdateScopeResourceCommandHandler : IRequestHandler<UpdateScopeResourceCommand, Result<Unit>>
{
    private readonly IScopeResourceRepository _repository;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<UpdateScopeResourceCommandHandler> _logger;

    public UpdateScopeResourceCommandHandler(
        IScopeResourceRepository repository,
        ISaveChanges saveChanges,
        ILogger<UpdateScopeResourceCommandHandler> logger)
    {
        _repository = repository;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<Unit>> Handle(UpdateScopeResourceCommand request, CancellationToken ct)
    {
        var resource = await _repository.GetByIdAsync(ScopeResourceId.From(request.Id), ct);
        if (resource == null)
        {
            return Result<Unit>.NotFound(
                $"Scope resource with ID {request.Id} not found");
        }

        resource.Update(request.Name, request.Description, request.DisplayOrder);

        await _repository.UpdateAsync(resource, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Scope resource updated: {Id}", request.Id);

        // Return Unit per CQRS - command succeeded with no data
        return Result<Unit>.Success(Unit.Value);
    }
}
