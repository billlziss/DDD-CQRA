using ApiKeyService.Application.Commands.ScopeResource;
using ApiKeyService.Domain.Interfaces;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class CreateScopeResourceCommandHandler : IRequestHandler<CreateScopeResourceCommand, Result<int>>
{
    private readonly IScopeResourceRepository _repository;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<CreateScopeResourceCommandHandler> _logger;

    public CreateScopeResourceCommandHandler(
        IScopeResourceRepository repository,
        ISaveChanges saveChanges,
        ILogger<CreateScopeResourceCommandHandler> logger)
    {
        _repository = repository;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<int>> Handle(CreateScopeResourceCommand request, CancellationToken ct)
    {
        // Check if resource code already exists
        var existing = await _repository.GetByCodeAsync(request.Code, ct);
        if (existing != null)
        {
            return Result<int>.Conflict(
                $"Scope resource with code '{request.Code}' already exists");
        }

        // Create scope resource
        var resource = Domain.Entities.ScopeResource.Create(
            request.Code,
            request.Name,
            request.Description,
            request.DisplayOrder);

        var savedResource = await _repository.InsertAsync(resource, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Scope resource created: {Code}", request.Code);

        // Return just the ID per CQRS
        return Result<int>.Success(savedResource.Id.Value);
    }
}
