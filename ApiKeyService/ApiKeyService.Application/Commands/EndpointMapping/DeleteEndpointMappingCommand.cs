using MediatR;

namespace ApiKeyService.Application.Commands;

public sealed record DeleteEndpointMappingCommand(
    int MappingId
) : IRequest<Result<Unit>>;

