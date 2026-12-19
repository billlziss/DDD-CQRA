namespace CompanyEnrichment.API.Models
{
    public sealed record AddressModel(
        string? Street, string? City, string? State, string? PostalCode, string? Country);
}
