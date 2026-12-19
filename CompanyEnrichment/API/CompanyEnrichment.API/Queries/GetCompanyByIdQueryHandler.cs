using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using MediatR;

namespace CompanyEnrichment.API.Queries
{
    public sealed class GetCompanyByIdQueryHandler : IRequestHandler<GetCompanyByIdQuery, Result<CompanyModel>>
    {
        private readonly ICompanyRepository _repository;

        public GetCompanyByIdQueryHandler(ICompanyRepository repository) => _repository = repository;

        public async Task<Result<CompanyModel>> Handle(GetCompanyByIdQuery request, CancellationToken ct)
        {
            var companyId = CompanyId.From(request.CompanyId);
            var company = await _repository.GetByIdAsync(companyId, ct);

            return company is null
                ? Result<CompanyModel>.NotFound($"Company {request.CompanyId} not found")
                : Result<CompanyModel>.Success(company.ToModel());
        }
    }
}
