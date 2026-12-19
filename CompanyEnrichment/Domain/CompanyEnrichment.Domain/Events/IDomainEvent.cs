using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Events
{
    public interface IDomainEvent
    {
        DateTime OccurredAt { get; }
    }
}
