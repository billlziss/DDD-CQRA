using System.ComponentModel.DataAnnotations;

namespace CompanyEnrichment.API.Models
{
    public sealed record CreateCompanyRequestModel
    {
        [Required, StringLength(500, MinimumLength = 1)]
        public string Name { get; init; } = string.Empty;

        [StringLength(255)]
        public string? Domain { get; init; }

        public bool EnrichImmediately { get; init; } = true;
    }
}
