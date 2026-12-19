using MediatR;

namespace ApiKeyService.Application.Commands;

public sealed record RevokeApiKeyCommand(
    int ApiKeyId,
    int UserId,
    string RevokedBy
) : IRequest<Result<Unit>>;

