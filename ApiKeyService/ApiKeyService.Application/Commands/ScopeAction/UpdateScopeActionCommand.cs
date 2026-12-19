using MediatR;

namespace ApiKeyService.Application.Commands.ScopeAction;

/// <summary>
/// Command to update a scope action.
/// Returns Unit per CQRS - use GetScopeActions query for updated data.
/// </summary>
public sealed record UpdateScopeActionCommand(
    int Id,
    string Name,
    string? Description,
    int DisplayOrder
) : IRequest<Result<Unit>>;
