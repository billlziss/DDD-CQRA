using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Queries
{
    public sealed record GetCompanyByIdQuery(Guid CompanyId) : IRequest<Result<CompanyModel>>;


}
