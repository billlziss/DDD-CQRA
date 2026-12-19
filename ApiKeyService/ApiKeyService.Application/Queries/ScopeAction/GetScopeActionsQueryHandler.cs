using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeAction;
using ApiKeyService.Domain.Interfaces;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class GetScopeActionsQueryHandler : IRequestHandler<GetScopeActionsQuery, Result<List<ScopeActionResponseModel>>>
{
    private readonly IScopeActionRepository _repository;

    public GetScopeActionsQueryHandler(IScopeActionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ScopeActionResponseModel>>> Handle(GetScopeActionsQuery request, CancellationToken ct)
    {
        var actions = request.ActiveOnly
            ? await _repository.GetActiveAsync(ct)
            : await _repository.GetAllAsync(ct);

        var response = actions.Select(a => a.ToResponse()).ToList();

        return Result<List<ScopeActionResponseModel>>.Success(response);
    }
}
