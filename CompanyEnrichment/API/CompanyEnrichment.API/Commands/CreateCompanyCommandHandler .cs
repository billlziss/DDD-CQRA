using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Interfaces;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CompanyEnrichment.API.Commands;

public sealed class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Result<CompanyModel>>
{
    private readonly ICompanyRepository _repository;
    private readonly IEnrichmentOrchestrator _enrichmentOrchestrator;
    private readonly ILogger<CreateCompanyCommandHandler> _logger;

    public CreateCompanyCommandHandler(
        ICompanyRepository repository,
        IEnrichmentOrchestrator enrichmentOrchestrator,
        ILogger<CreateCompanyCommandHandler> logger)
    {
        _repository = repository;
        _enrichmentOrchestrator = enrichmentOrchestrator;
        _logger = logger;
    }

    public async Task<Result<CompanyModel>> Handle(CreateCompanyCommand request, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(request.Domain))
        {
            var domain = CompanyDomain.From(request.Domain);
            if (await _repository.ExistsAsync(domain, ct))
                return Result<CompanyModel>.Conflict($"Company with domain {request.Domain} already exists");
        }

        var companyDomain = string.IsNullOrWhiteSpace(request.Domain) ? null : CompanyDomain.From(request.Domain);
        var company = Company.Create(request.Name, companyDomain);

        await _repository.AddAsync(company, ct);
        await _repository.SaveChangesAsync(ct);

        _logger.LogInformation("Created company {CompanyId} with name {Name}", company.Id, company.Name);

        if (request.EnrichImmediately)
        {
            await _enrichmentOrchestrator.EnrichAsync(company, ct);
            await _repository.SaveChangesAsync(ct);
        }

        return Result<CompanyModel>.Success(company.ToModel());
    }
}
