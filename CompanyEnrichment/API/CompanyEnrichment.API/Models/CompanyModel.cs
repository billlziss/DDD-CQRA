namespace CompanyEnrichment.API.Models
{
    public sealed record CompanyModel
    {
        public Guid Id { get; init; }
        public string? Domain { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? LegalName { get; init; }
        public string? Description { get; init; }
        public string? Industry { get; init; }
        public string? Sector { get; init; }
        public int? EmployeeCount { get; init; }
        public string? EmployeeRange { get; init; }
        public decimal? AnnualRevenue { get; init; }
        public string? RevenueCurrency { get; init; }
        public int? FoundedYear { get; init; }
        public AddressModel? Address { get; init; }
        public SocialProfilesModel? SocialProfiles { get; init; }
        public string? LogoUrl { get; init; }
        public string? Phone { get; init; }
        public int EnrichmentScore { get; init; }
        public string Status { get; init; } = string.Empty;
        public string? EnrichmentSource { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? EnrichedAt { get; init; }
    }
}
