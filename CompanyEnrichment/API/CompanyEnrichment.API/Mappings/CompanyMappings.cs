using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.ValueObjects;
using CompanyEnrichment.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Interfaces
{
    public static class CompanyMappings
    {
        public static CompanyModel ToModel(this Company company) => new()
        {
            Id = company.Id.Value,
            Domain = company.Domain?.Value,
            Name = company.Name,
            LegalName = company.LegalName,
            Description = company.Description,
            Industry = company.Industry,
            Sector = company.Sector,
            EmployeeCount = company.EmployeeCount,
            EmployeeRange = company.EmployeeRange,
            AnnualRevenue = company.AnnualRevenue?.Amount,
            RevenueCurrency = company.AnnualRevenue?.Currency,
            FoundedYear = company.FoundedYear,
            Address = company.Address.ToModel(),
            SocialProfiles = company.SocialProfiles.ToModel(),
            LogoUrl = company.LogoUrl,
            Phone = company.Phone,
            EnrichmentScore = company.EnrichmentScore.Value,
            Status = company.Status.ToString(),
            EnrichmentSource = company.EnrichmentSource,
            CreatedAt = company.CreatedAt,
            EnrichedAt = company.EnrichedAt
        };

        public static CompanySummaryModel ToSummaryModel(this Company company) => new(
            company.Id.Value, company.Name, company.Domain?.Value,
            company.Industry, company.EnrichmentScore.Value, company.Status.ToString());

        public static AddressModel? ToModel(this Address address) =>
                address.IsEmpty ? null : new(address.Street, address.City, address.State, address.PostalCode, address.Country);

        public static SocialProfilesModel? ToModel(this SocialProfiles profiles) =>
            profiles == SocialProfiles.Empty ? null : new(profiles.LinkedIn, profiles.Twitter, profiles.Facebook, profiles.Crunchbase);

    }
}
