using CompanyEnrichment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.DomainObjects
{
    public sealed record EnrichmentData
    {
        public string? LegalName { get; init; }
        public string? Description { get; init; }
        public string? Industry { get; init; }
        public string? Sector { get; init; }
        public int? EmployeeCount { get; init; }
        public string? EmployeeRange { get; init; }
        public Money? AnnualRevenue { get; init; }
        public int? FoundedYear { get; init; }
        public Address? Address { get; init; }
        public SocialProfiles? SocialProfiles { get; init; }
        public string? LogoUrl { get; init; }
        public string? Phone { get; init; }
        public required string Source { get; init; }
    }
}
