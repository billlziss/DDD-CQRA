using ApiKeyService.Application.Queries;
using Datum.Shared.Api.Authentication;
using MediatR;

namespace ApiKeyService.API.Authentication;

/// <summary>
/// Validates API keys using MediatR to query the local database.
/// Use this implementation in ApiKeyService where API keys are stored locally.
/// </summary>
public class MediatRApiKeyValidator : IApiKeyValidator
{
    private readonly IMediator _mediator;

    public MediatRApiKeyValidator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<ApiKeyValidationResult> ValidateAsync(string apiKey, CancellationToken cancellationToken = default)
    {
        var query = new ValidateApiKeyQuery(apiKey);
        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess || result.Value == null)
        {
            return ApiKeyValidationResult.Failed(result.Error ?? "Invalid API key");
        }

        var validationResult = result.Value;

        if (!validationResult.IsValid)
        {
            return ApiKeyValidationResult.Failed(validationResult.ErrorMessage ?? "Invalid API key");
        }

        return ApiKeyValidationResult.Success(
            validationResult.UserId,
            validationResult.ApiKeyId.ToString(),
            validationResult.Scopes);
    }
}
