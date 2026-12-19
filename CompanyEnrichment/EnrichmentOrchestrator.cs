using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Interfaces;

namespace CompanyEnrichment.Infrastructure.Services;

public sealed class EnrichmentOrchestrator : IEnrichmentOrchestrator
{
    private readonly IEnumerable<IEnrichmentProvider> _providers;
    private readonly ILogger<EnrichmentOrchestrator> _logger;

    public EnrichmentOrchestrator(
        IEnumerable<IEnrichmentProvider> providers,
        ILogger<EnrichmentOrchestrator> logger)
    {
        _providers = providers.OrderBy(p => p.Priority);
        _logger = logger;
    }

    public async Task<bool> EnrichAsync(Company company, CancellationToken ct = default)
    {
        foreach (var provider in _providers)
        {
            try
            {
                if (!await provider.IsAvailableAsync(ct))
                {
                    _logger.LogWarning("Provider {Provider} is not available", provider.ProviderName);
                    continue;
                }

                var data = await provider.EnrichAsync(company.Name, company.Domain?.Value, ct);

                if (data is not null)
                {
                    company.ApplyEnrichment(data);
                    _logger.LogInformation(
                        "Enriched company {CompanyId} using {Provider}, score: {Score}",
                        company.Id, provider.ProviderName, company.EnrichmentScore.Value);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enriching company {CompanyId} with provider {Provider}",
                    company.Id, provider.ProviderName);
            }
        }

        company.MarkEnrichmentFailed("No provider returned data");
        return false;
    }
}
