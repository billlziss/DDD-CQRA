namespace CompanyEnrichment.API.Models
{
    public sealed record EnrichmentResultModel(
        Guid CompanyId, bool Success, int EnrichmentScore, string? Source, string? ErrorMessage);
}
                                                                                                                                                                                                                                                      