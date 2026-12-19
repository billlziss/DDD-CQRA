using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Enums
{
    public enum EnrichmentStatus
    {
        Pending = 0,
        Enriched = 1,
        Failed = 2,
        RefreshPending = 3,
        PartiallyEnriched = 4
    }
}
