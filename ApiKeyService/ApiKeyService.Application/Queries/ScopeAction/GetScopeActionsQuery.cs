using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using MediatR;

namespace ApiKeyService.Application.Queries.ScopeAction;

public sealed record GetScopeActionsQuery(
    bool ActiveOnly = false
) : IRequest<Result<List<ScopeActionResponseModel>>>;
