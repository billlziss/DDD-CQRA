using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Exceptions
{
    public sealed class DuplicateCompanyException : DomainException
    {
        public string Domain { get; }

        public DuplicateCompanyException(string domain)
            : base($"Company with domain {domain} already exists")
        {
            Domain = domain;
        }
    }
}
