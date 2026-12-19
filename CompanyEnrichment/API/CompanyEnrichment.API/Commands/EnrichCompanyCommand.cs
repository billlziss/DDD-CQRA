using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Commands;

public sealed record EnrichCompanyCommand(Guid CompanyId) : IRequest<Result<EnrichmentResultModel>>;
