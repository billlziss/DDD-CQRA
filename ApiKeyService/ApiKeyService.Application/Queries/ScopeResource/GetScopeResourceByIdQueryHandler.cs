using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeResource;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using MediatR;

namespace ApiKeyService.Application.Queries.Handlers;

public sealed class GetScopeResourceByIdQueryHandler : IRequestHandler<GetScopeResourceByIdQuery, Result<ScopeResourceResponseModel>>
{
    private readonly IScopeResourceRepository _repository;

    public GetScopeResourceByIdQueryHandler(IScopeResourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ScopeResourceResponseModel>> Handle(GetScopeResourceByIdQuery request, CancellationToken ct)
    {
        var resource = await _repository.GetByIdAsync(ScopeResourceId.From(request.Id), ct);

        if (resource == null)
        {
            return Result<ScopeResourceResponseModel>.NotFound(
                $"Scope resource with ID {request.Id} not found");
        }

        var response = resource.ToResponse();

        return Result<ScopeResourceResponseModel>.Success(response);
    }
}
