using ApiKeyService.Application.Mappings;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class GetApiKeysByUserIdQueryHandler : IRequestHandler<GetApiKeysByUserIdQuery, Result<List<ApiKeyMetadataResponseModel>>>
{
    private readonly IApiKeyRepository _repository;

    public GetApiKeysByUserIdQueryHandler(IApiKeyRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ApiKeyMetadataResponseModel>>> Handle(GetApiKeysByUserIdQuery request, CancellationToken ct)
    {
        var userId = UserId.From(request.UserId);
        var apiKeys = await _repository.GetByUserIdAsync(userId, ct);

        var response = apiKeys.Select(apiKey => apiKey.ToMetadataResponse()).ToList();

        return Result<List<ApiKeyMetadataResponseModel>>.Success(response);
    }
}
