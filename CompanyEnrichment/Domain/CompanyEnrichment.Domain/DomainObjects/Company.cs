using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using CompanyEnrichment.Domain.Events;
using CompanyEnrichment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.DomainObjects
{
    public  class Company : IAggregateRoot
    {

        public Address Address { get; private set; } = Address.Empty;
        public Money? AnnualRevenue { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public CompanyDomain? Domain { get; private set; }
        public string? Description { get; private set; }
        public int? EmployeeCount { get; private set; }
        public string? EmployeeRange { get; private set; }
        public DateTime? EnrichedAt { get; private set; }
        public string? EnrichmentSource { get; private set; }
        public EnrichmentScore EnrichmentScore { get; private set; }
        public int? FoundedYear { get; private set; }
        public CompanyId Id { get; private set; }
        public string? Industry { get; private set; }
        public DateTime? LastRefreshedAt { get; private set; }
        public string? LegalName { get; private set; }
        public string? LogoUrl { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Phone { get; private set; }
        public string? Sector { get; private set; }
        public SocialProfiles SocialProfiles { get; private set; } = SocialProfiles.Empty;
        public EnrichmentStatus Status { get; private set; }

        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        private Company() { } // EF Core

        public static Company Create(string name, CompanyDomain? domain = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Company name is required", nameof(name));

            var company = new Company
            {
                Id = CompanyId.Create(),
                Name = name.Trim(),
                Domain = domain,
                Status = EnrichmentStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                EnrichmentScore = EnrichmentScore.From(0)
            };

            company._domainEvents.Add(new CompanyCreatedEvent(company.Id, company.Name, domain?.Value));
            return company;
        }

        public void ApplyEnrichment(EnrichmentData data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));

            LegalName = data.LegalName ?? LegalName;
            Description = data.Description ?? Description;
            Industry = data.Industry ?? Industry;
            Sector = data.Sector ?? Sector;
            EmployeeCount = data.EmployeeCount ?? EmployeeCount;
            EmployeeRange = data.EmployeeRange ?? EmployeeRange;
            AnnualRevenue = data.AnnualRevenue ?? AnnualRevenue;
            FoundedYear = data.FoundedYear ?? FoundedYear;
            Address = data.Address ?? Address;
            SocialProfiles = data.SocialProfiles ?? SocialProfiles;
            LogoUrl = data.LogoUrl ?? LogoUrl;
            Phone = data.Phone ?? Phone;
            EnrichmentSource = data.Source;

            Status = EnrichmentStatus.Enriched;
            EnrichedAt = DateTime.UtcNow;
            LastRefreshedAt = DateTime.UtcNow;
            EnrichmentScore = EnrichmentScore.Calculate(this);

            _domainEvents.Add(new CompanyEnrichedEvent(Id, EnrichmentScore.Value, data.Source));
        }

        public void MarkEnrichmentFailed(string reason)
        {
            Status = EnrichmentStatus.Failed;
            _domainEvents.Add(new EnrichmentFailedEvent(Id, reason));
        }

        public void RequestRefresh()
        {
            if (Status == EnrichmentStatus.Pending)
                throw new InvalidOperationException("Cannot refresh a company that hasn't been enriched yet");

            Status = EnrichmentStatus.RefreshPending;
            _domainEvents.Add(new EnrichmentRefreshRequestedEvent(Id));
        }

        public bool NeedsRefresh(int refreshThresholdDays = 30) =>
            LastRefreshedAt.HasValue &&
            DateTime.UtcNow - LastRefreshedAt.Value > TimeSpan.FromDays(refreshThresholdDays);

        public void ClearDomainEvents() => _domainEvents.Clear();        
    }
}
