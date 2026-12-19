using CompanyEnrichment.Domain.DomainObjects;

namespace CompanyEnrichment.API.Interfaces;

public interface IEnrichmentOrchestrator
{
    Task<bool> EnrichAsync(Company company, CancellationToken ct = default);
}