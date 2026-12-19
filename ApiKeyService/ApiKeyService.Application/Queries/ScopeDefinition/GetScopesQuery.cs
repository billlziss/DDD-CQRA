using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public sealed record GetScopesQuery() : IRequest<Result<List<ScopeDefinitionResponseModel>>>;

