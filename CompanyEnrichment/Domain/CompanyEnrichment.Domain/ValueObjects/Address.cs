using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.ValueObjects
{
    public class Address
    {
        public string? Street { get; init; }
        public string? City { get; init; }
        public string? State { get; init; }
        public string? PostalCode { get; init; }
        public string? Country { get; init; }

        public static Address Empty => new();

        public bool IsEmpty => string.IsNullOrWhiteSpace(Street) &&
                               string.IsNullOrWhiteSpace(City) &&
                               string.IsNullOrWhiteSpace(Country);

        public string ToSingleLine() =>
            string.Join(", ", new[] { Street, City, State, PostalCode, Country }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
    }
}
