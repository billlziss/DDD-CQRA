using ApiKeyService.Application.Models.ApiKey;
using MediatR;

namespace ApiKeyService.Application.Commands;

/// <summary>
/// Command to create a new API key.
/// Returns minimal result per CQRS - just ID and PlaintextKey.
/// Use GetApiKeyById query for full metadata.
/// </summary>
public sealed record CreateApiKeyCommand(
    int UserId,
    string CreatedBy,
    ApiKeyCreateRequestModel Request
) : IRequest<Result<ApiKeyCreatedResult>>;

