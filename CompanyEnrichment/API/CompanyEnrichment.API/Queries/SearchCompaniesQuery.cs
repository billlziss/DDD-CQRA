using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Queries;

public sealed record SearchCompaniesQuery(
    string? SearchTerm,
    string? Industry,
    EnrichmentStatus? Status,
    int? MinEnrichmentScore,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<CompanySummary>>;
