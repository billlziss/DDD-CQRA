using CompanyEnrichment.API.Common;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.API.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using MediatR;

namespace CompanyEnrichment.API.Commands
{
    public sealed class EnrichCompanyCommandHandler : IRequestHandler<EnrichCompanyCommand, Result<EnrichmentResultModel>>
    {
        private readonly ICompanyRepository _repository;
        private readonly IEnrichmentOrchestrator _enrichmentOrchestrator;
        private readonly ILogger<EnrichCompanyCommandHandler> _logger;

        public EnrichCompanyCommandHandler(
            ICompanyRepository repository,
            IEnrichmentOrchestrator enrichmentOrchestrator,
            ILogger<EnrichCompanyCommandHandler> logger)
        {
            _repository = repository;
            _enrichmentOrchestrator = enrichmentOrchestrator;
            _logger = logger;
        }

        public async Task<Result<EnrichmentResultModel>> Handle(EnrichCompanyCommand request, CancellationToken ct)
        {
            var companyId = CompanyId.From(request.CompanyId);
            var company = await _repository.GetByIdAsync(companyId, ct);

            if (company is null)
                return Result<EnrichmentResultModel>.NotFound($"Company {request.CompanyId} not found");

            var success = await _enrichmentOrchestrator.EnrichAsync(company, ct);
            await _repository.SaveChangesAsync(ct);

            var result = new EnrichmentResultModel(
                company.Id.Value, success, company.EnrichmentScore.Value,
                company.EnrichmentSource, success ? null : "Enrichment failed or returned no data");

            return Result<EnrichmentResultModel>.Success(result);
        }
    }
}
