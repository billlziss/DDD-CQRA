using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using MediatR;

namespace CompanyEnrichment.API.Queries;

public sealed class GetCompanyByDomainQueryHandler : IRequestHandler<GetCompanyByDomainQuery, Result<CompanyModel>>
{
    private readonly ICompanyRepository _repository;

    public GetCompanyByDomainQueryHandler(ICompanyRepository repository) => _repository = repository;

    public async Task<Result<CompanyModel>> Handle(GetCompanyByDomainQuery request, CancellationToken ct)
    {
        var domain = CompanyDomain.From(request.Domain);
        var company = await _repository.GetByDomainAsync(domain, ct);

        return company is null
            ? Result<CompanyModel>.NotFound($"Company with domain {request.Domain} not found")
            : Result<CompanyModel>.Success(company.ToModel());
    }
}
