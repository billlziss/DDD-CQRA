using CompanyEnrichment.Domain.Enums;

namespace CompanyEnrichment.Domain.Interfaces
{
    public interface ICompanyReadRepository
    {
        Task<PagedResult<CompanySummary>> SearchAsync(
            string? searchTerm, string? industry, EnrichmentStatus? status,
            int? minEnrichmentScore, int page, int pageSize, CancellationToken ct = default);

        Task<IReadOnlyList<CompanySummary>> GetStaleCompaniesAsync(
            int staleThresholdDays = 30, int limit = 100, CancellationToken ct = default);
    }
}
