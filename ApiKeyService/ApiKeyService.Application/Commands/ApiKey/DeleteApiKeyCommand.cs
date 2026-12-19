using MediatR;

namespace ApiKeyService.Application.Commands;

public sealed record DeleteApiKeyCommand(
    int ApiKeyId,
    int UserId
) : IRequest<Result<Unit>>;

