namespace CompanyEnrichment.API.Models
{
    public sealed record BulkEnrichResultModel(
        int TotalRequested, int Succeeded, int Failed, IReadOnlyList<EnrichmentResultModel> Results);
}
