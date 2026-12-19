using MediatR;

namespace ApiKeyService.Application.Commands.ScopeResource;

/// <summary>
/// Command to create a scope resource.
/// Returns just the ID per CQRS - use GetScopeResources query for full data.
/// </summary>
public sealed record CreateScopeResourceCommand(
    string Code,
    string Name,
    string? Description = null,
    int DisplayOrder = 0
) : IRequest<Result<int>>;
