using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.ValueObjects
{
    public sealed class CompanyDomain : IEquatable<CompanyDomain>
    {
        public string Value { get; }

        private CompanyDomain(string value) => Value = value.ToLowerInvariant();

        public static CompanyDomain From(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("Domain cannot be empty", nameof(domain));

            // Strip protocol and www if present
            var cleaned = domain
                .Replace("https://", "")
                .Replace("http://", "")
                .Replace("www.", "")
                .Split('/')[0]
                .ToLowerInvariant()
                .Trim();

            if (!IsValidDomain(cleaned))
                throw new DomainValidationException($"Invalid domain format: {domain}");

            return new CompanyDomain(cleaned);
        }

        private static bool IsValidDomain(string domain) =>
            !string.IsNullOrEmpty(domain) &&
            domain.Contains('.') &&
            !domain.StartsWith('.') &&
            !domain.EndsWith('.');

        public bool Equals(CompanyDomain? other) => other is not null && Value == other.Value;
        public override bool Equals(object? obj) => obj is CompanyDomain other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value;
    }
}
