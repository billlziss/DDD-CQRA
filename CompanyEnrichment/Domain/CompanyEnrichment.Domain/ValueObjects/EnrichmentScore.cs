using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CompanyEnrichment.Domain.DomainObjects;

namespace CompanyEnrichment.Domain.ValueObjects
{
    public readonly record struct EnrichmentScore
    {
        public int Value { get; }
        public const int MaxScore = 100;

        private EnrichmentScore(int value) => Value = value;

        public static EnrichmentScore From(int value) => value switch
        {
            < 0 => new EnrichmentScore(0),
            > MaxScore => new EnrichmentScore(MaxScore),
            _ => new EnrichmentScore(value)
        };

        public static EnrichmentScore Calculate(Company company)
        {
            var score = 0;
            if (!string.IsNullOrWhiteSpace(company.Name)) score += 15;
            if (company.Domain is not null) score += 15;
            if (!string.IsNullOrWhiteSpace(company.Description)) score += 10;
            if (!string.IsNullOrWhiteSpace(company.Industry)) score += 10;
            if (company.EmployeeCount.HasValue) score += 10;
            if (company.AnnualRevenue.HasValue) score += 10;
            if (company.FoundedYear.HasValue) score += 5;
            if (!company.Address.IsEmpty) score += 10;
            if (company.SocialProfiles != SocialProfiles.Empty) score += 10;
            if (!string.IsNullOrWhiteSpace(company.LogoUrl)) score += 5;
            return From(score);
        }
    }
}
