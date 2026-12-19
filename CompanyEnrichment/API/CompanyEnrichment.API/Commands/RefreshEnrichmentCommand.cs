using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Commands;

public sealed record RefreshEnrichmentCommand(Guid CompanyId) : IRequest<Result<EnrichmentResultModel>>;
