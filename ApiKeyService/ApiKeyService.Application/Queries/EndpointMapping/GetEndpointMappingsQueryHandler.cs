using ApiKeyService.Application.Mappings;
using ApiKeyService.Domain.Interfaces;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class GetEndpointMappingsQueryHandler : IRequestHandler<GetEndpointMappingsQuery, Result<List<EndpointMappingResponseModel>>>
{
    private readonly IEndpointScopeMappingRepository _repository;

    public GetEndpointMappingsQueryHandler(IEndpointScopeMappingRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<EndpointMappingResponseModel>>> Handle(GetEndpointMappingsQuery request, CancellationToken ct)
    {
        var mappings = await _repository.GetActiveAsync(ct);

        var response = mappings.Select(m => m.ToResponse()).ToList();

        return Result<List<EndpointMappingResponseModel>>.Success(response);
    }
}
