using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeResource;
using ApiKeyService.Domain.Interfaces;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class GetScopeResourcesQueryHandler : IRequestHandler<GetScopeResourcesQuery, Result<List<ScopeResourceResponseModel>>>
{
    private readonly IScopeResourceRepository _repository;

    public GetScopeResourcesQueryHandler(IScopeResourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ScopeResourceResponseModel>>> Handle(GetScopeResourcesQuery request, CancellationToken ct)
    {
        var resources = request.ActiveOnly
            ? await _repository.GetActiveAsync(ct)
            : await _repository.GetAllAsync(ct);

        var response = resources.Select(r => r.ToResponse()).ToList();

        return Result<List<ScopeResourceResponseModel>>.Success(response);
    }
}
