using MediatR;

namespace ApiKeyService.Application.Commands.ScopeAction;

/// <summary>
/// Command to create a scope action.
/// Returns just the ID per CQRS - use GetScopeActions query for full data.
/// </summary>
public sealed record CreateScopeActionCommand(
    string Code,
    string Name,
    string? Description = null,
    int DisplayOrder = 0
) : IRequest<Result<int>>;
