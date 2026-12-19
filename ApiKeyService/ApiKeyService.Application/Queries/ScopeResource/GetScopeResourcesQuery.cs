using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using MediatR;

namespace ApiKeyService.Application.Queries.ScopeResource;

public sealed record GetScopeResourcesQuery(
    bool ActiveOnly = false
) : IRequest<Result<List<ScopeResourceResponseModel>>>;
