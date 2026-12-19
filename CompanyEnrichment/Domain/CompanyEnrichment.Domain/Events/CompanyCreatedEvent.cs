using CompanyEnrichment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Events
{
    public sealed record CompanyCreatedEvent(
        CompanyId CompanyId,
        string Name,
        string? Domain) : IDomainEvent
    {
        public DateTime OccurredAt { get; } = DateTime.UtcNow;
    }
}
