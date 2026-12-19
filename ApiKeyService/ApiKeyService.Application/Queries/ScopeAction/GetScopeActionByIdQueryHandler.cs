using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeAction;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class GetScopeActionByIdQueryHandler : IRequestHandler<GetScopeActionByIdQuery, Result<ScopeActionResponseModel>>
{
    private readonly IScopeActionRepository _repository;

    public GetScopeActionByIdQueryHandler(IScopeActionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ScopeActionResponseModel>> Handle(GetScopeActionByIdQuery request, CancellationToken ct)
    {
        var action = await _repository.GetByIdAsync(ScopeActionId.From(request.Id), ct);

        if (action == null)
        {
            return Result<ScopeActionResponseModel>.NotFound(
                $"Scope action with ID {request.Id} not found");
        }

        var response = action.ToResponse();

        return Result<ScopeActionResponseModel>.Success(response);
    }
}
