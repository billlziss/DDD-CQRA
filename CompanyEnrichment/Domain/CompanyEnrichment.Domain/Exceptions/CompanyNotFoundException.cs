using CompanyEnrichment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Exceptions
{
    public sealed class CompanyNotFoundException : DomainException
    {
        public CompanyId CompanyId { get; }

        public CompanyNotFoundException(CompanyId companyId)
            : base($"Company with ID {companyId} was not found")
        {
            CompanyId = companyId;
        }
    }
}
