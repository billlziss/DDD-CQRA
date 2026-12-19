using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.ValueObjects
{
    public readonly record struct CompanyId
    {
        public Guid Value { get; }

        private CompanyId(Guid value) => Value = value;

        public static CompanyId Create() => new(Guid.NewGuid());
        public static CompanyId From(Guid value) => value == Guid.Empty
            ? throw new ArgumentException("CompanyId cannot be empty", nameof(value))
            : new(value);

        public override string ToString() => Value.ToString();
    }
}
