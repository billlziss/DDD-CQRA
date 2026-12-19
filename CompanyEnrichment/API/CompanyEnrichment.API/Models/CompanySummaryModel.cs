namespace CompanyEnrichment.API.Models;

public sealed record CompanySummaryModel(
    Guid Id,
    string Name,
    string? Domain,
    string? Industry,
    int EnrichmentScore,
    string Status);
