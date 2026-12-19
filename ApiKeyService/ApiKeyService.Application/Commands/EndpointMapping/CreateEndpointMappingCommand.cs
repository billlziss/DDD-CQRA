using MediatR;

namespace ApiKeyService.Application.Commands;

/// <summary>
/// Command to create a new endpoint mapping.
/// Returns just the ID per CQRS - use GetEndpointMappings query for full data.
/// </summary>
public sealed record CreateEndpointMappingCommand(
    string HttpMethod,
    string Route,
    List<string> RequiredScopes
) : IRequest<Result<int>>;

