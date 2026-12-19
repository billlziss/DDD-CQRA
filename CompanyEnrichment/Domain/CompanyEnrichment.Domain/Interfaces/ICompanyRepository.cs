using CompanyEnrichment.Domain.ValueObjects;
using CompanyEnrichment.Domain.DomainObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.Interfaces
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByIdAsync(CompanyId id, CancellationToken ct = default);
        Task<Company?> GetByDomainAsync(CompanyDomain domain, CancellationToken ct = default);
        Task<IReadOnlyList<Company>> GetByIdsAsync(IEnumerable<CompanyId> ids, CancellationToken ct = default);
        Task<bool> ExistsAsync(CompanyDomain domain, CancellationToken ct = default);
        Task AddAsync(Company company, CancellationToken ct = default);
        void Update(Company company);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
