using CompanyEnrichment.Domain.DomainObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Interfaces
{
    public interface IEnrichmentProvider
    {
        string ProviderName { get; }
        int Priority { get; }
        Task<EnrichmentData?> EnrichAsync(string companyName, string? domain, CancellationToken ct = default);
        Task<bool> IsAvailableAsync(CancellationToken ct = default);
    }
}
