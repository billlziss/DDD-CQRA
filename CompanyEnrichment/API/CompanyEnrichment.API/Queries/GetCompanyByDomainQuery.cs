using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Queries;

public sealed record GetCompanyByDomainQuery(string Domain) : IRequest<Result<CompanyModel>>;
