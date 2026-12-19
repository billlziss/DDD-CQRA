using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Commands
{
    public sealed record BulkEnrichCommand(IReadOnlyList<Guid> CompanyIds) : IRequest<Result<BulkEnrichResultModel>>;
}
