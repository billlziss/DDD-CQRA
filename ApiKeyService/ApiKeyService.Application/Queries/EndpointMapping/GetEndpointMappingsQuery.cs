using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public sealed record GetEndpointMappingsQuery() : IRequest<Result<List<EndpointMappingResponseModel>>>;

