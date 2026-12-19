using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Exceptions
{
    public sealed class DomainValidationException : DomainException
    {
        public DomainValidationException(string message) : base(message) { }
    }
}
