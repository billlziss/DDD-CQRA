using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public sealed record GetApiKeyByIdQuery(
    int ApiKeyId,
    int UserId
) : IRequest<Result<ApiKeyMetadataResponseModel>>;

