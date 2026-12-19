using ApiKeyService.Application.Services;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class ValidateApiKeyQueryHandler : IRequestHandler<ValidateApiKeyQuery, Result<ApiKeyValidationResponseModel>>
{
    private readonly IApiKeyValidationService _validationService;

    public ValidateApiKeyQueryHandler(IApiKeyValidationService validationService)
    {
        _validationService = validationService;
    }

    public async Task<Result<ApiKeyValidationResponseModel>> Handle(ValidateApiKeyQuery request, CancellationToken ct)
    {
        var result = await _validationService.ValidateAsync(request.PlaintextKey, ct);

        if (!result.IsSuccess)
        {
            return Result<ApiKeyValidationResponseModel>.Failure(result.Error!, result.ErrorType ?? ResultErrorType.Validation);
        }

        var validation = result.Value!;
        return Result<ApiKeyValidationResponseModel>.Success(new ApiKeyValidationResponseModel(
            IsValid: validation.IsValid,
            UserId: validation.UserId,
            ApiKeyId: validation.ApiKeyId,
            Scopes: validation.Scopes ?? new List<string>(),
            ErrorMessage: null
        ));
    }
}
