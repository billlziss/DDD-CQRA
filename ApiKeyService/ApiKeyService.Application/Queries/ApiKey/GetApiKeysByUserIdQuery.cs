using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public sealed record GetApiKeysByUserIdQuery(
    int UserId
) : IRequest<Result<List<ApiKeyMetadataResponseModel>>>;

