using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public sealed class CreateEndpointMappingCommandHandler : IRequestHandler<CreateEndpointMappingCommand, Result<int>>
{
    private readonly IEndpointScopeMappingRepository _repository;
    private readonly IScopeValidationService _scopeValidationService;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<CreateEndpointMappingCommandHandler> _logger;

    public CreateEndpointMappingCommandHandler(
        IEndpointScopeMappingRepository repository,
        IScopeValidationService scopeValidationService,
        ISaveChanges saveChanges,
        ILogger<CreateEndpointMappingCommandHandler> logger)
    {
        _repository = repository;
        _scopeValidationService = scopeValidationService;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public async Task<Result<int>> Handle(CreateEndpointMappingCommand request, CancellationToken ct)
    {
        // Validate that required scopes exist
        var invalidScopes = await _scopeValidationService.ValidateScopesAsync(request.RequiredScopes, ct);
        if (invalidScopes.Any())
        {
            return Result<int>.Failure(
                $"Invalid scopes: {string.Join(", ", invalidScopes)}");
        }

        // Check if mapping already exists
        var existing = await _repository.GetByRouteAsync(
            request.HttpMethod.ToUpper(),
            request.Route.ToLower(),
            ct);

        if (existing != null)
        {
            return Result<int>.Conflict(
                $"Endpoint mapping already exists for {request.HttpMethod} {request.Route}");
        }

        // Create mapping with value objects
        var httpMethod = HttpMethodType.From(request.HttpMethod);
        var route = Route.From(request.Route);

        var scopes = request.RequiredScopes.Select(s => Scope.From(s)).ToList();
        var mapping = EndpointScopeMapping.Create(
            httpMethod,
            route,
            scopes);

        var savedMapping = await _repository.InsertAsync(mapping, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Endpoint mapping created: {HttpMethod} {Route}",
            httpMethod.Value, route.Value);

        // Return just the ID per CQRS
        return Result<int>.Success(savedMapping.Id.Value);
    }
}
