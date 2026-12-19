using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using MediatR;

namespace ApiKeyService.Application.Queries.ScopeResource;

public sealed record GetScopeResourceByIdQuery(
    int Id
) : IRequest<Result<ScopeResourceResponseModel>>;
