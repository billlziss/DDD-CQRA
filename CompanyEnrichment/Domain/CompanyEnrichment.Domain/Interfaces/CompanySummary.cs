using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Interfaces
{
    public sealed record CompanySummary(Guid Id, string Name, string? Domain, 
                                            string? Industry, int EnrichmentScore, string Status);
    
}
