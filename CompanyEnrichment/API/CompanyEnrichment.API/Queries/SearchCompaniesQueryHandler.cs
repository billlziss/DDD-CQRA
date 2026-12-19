using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Queries;

public sealed class SearchCompaniesQueryHandler : IRequestHandler<SearchCompaniesQuery, PagedResult<CompanySummary>>
{
    private readonly ICompanyReadRepository _readRepository;

    public SearchCompaniesQueryHandler(ICompanyReadRepository readRepository)
        => _readRepository = readRepository;

    public async Task<PagedResult<CompanySummary>> Handle(SearchCompaniesQuery request, CancellationToken ct)
    {
        return await _readRepository.SearchAsync(
            request.SearchTerm,
            request.Industry,
            request.Status,
            request.MinEnrichmentScore,
            request.Page,
            request.PageSize,
            ct);
    }
}
