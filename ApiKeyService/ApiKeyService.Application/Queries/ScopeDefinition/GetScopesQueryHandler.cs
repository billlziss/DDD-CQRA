using ApiKeyService.Application.Mappings;
using ApiKeyService.Domain.Interfaces;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class GetScopesQueryHandler : IRequestHandler<GetScopesQuery, Result<List<ScopeDefinitionResponseModel>>>
{
    private readonly IScopeDefinitionRepository _repository;

    public GetScopesQueryHandler(IScopeDefinitionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ScopeDefinitionResponseModel>>> Handle(GetScopesQuery request, CancellationToken ct)
    {
        var scopes = await _repository.GetActiveAsync(ct);

        var response = scopes.Select(s => s.ToResponse()).ToList();

        return Result<List<ScopeDefinitionResponseModel>>.Success(response);
    }
}
