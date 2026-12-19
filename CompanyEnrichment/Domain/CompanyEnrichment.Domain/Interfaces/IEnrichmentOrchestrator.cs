using CompanyEnrichment.Domain.DomainObjects;

namespace CompanyEnrichment.Domain.Interfaces;

public interface IEnrichmentOrchestrator
{
    Task<bool> EnrichAsync(Company company, CancellationToken ct = default);
}