using MediatR;

namespace ApiKeyService.Application.Commands;

/// <summary>
/// Command to create a scope definition.
/// Returns just the ID per CQRS - use GetScopeDefinitions query for full data.
/// </summary>
public sealed record CreateScopeDefinitionCommand(
    int ActionId,
    int ResourceId,
    string? Description = null
) : IRequest<Result<int>>;
