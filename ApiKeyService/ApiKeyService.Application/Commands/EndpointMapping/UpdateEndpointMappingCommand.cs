using MediatR;

namespace ApiKeyService.Application.Commands;

/// <summary>
/// Command to update an endpoint mapping.
/// Returns Unit (void) per CQRS - use GetEndpointMappings query for updated data.
/// </summary>
public sealed record UpdateEndpointMappingCommand(
    int MappingId,
    List<string> RequiredScopes
) : IRequest<Result<Unit>>;

