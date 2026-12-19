using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.DataAccess.Repositories
{
    public sealed class CompanyRepository : ICompanyRepository
    {
        private readonly CompanyEnrichmentDbContext _context;

        public CompanyRepository(CompanyEnrichmentDbContext context)
        {
            _context = context;
        }

        public async Task<Company?> GetByIdAsync(CompanyId id, CancellationToken ct = default)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public async Task<Company?> GetByDomainAsync(CompanyDomain domain, CancellationToken ct = default)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.Domain != null && c.Domain == domain, ct);
        }

        public async Task<IReadOnlyList<Company>> GetByIdsAsync(
            IEnumerable<CompanyId> ids,
            CancellationToken ct = default)
        {
            var idList = ids.ToList();
            return await _context.Companies
                .Where(c => idList.Contains(c.Id))
                .ToListAsync(ct);
        }

        public async Task<bool> ExistsAsync(CompanyDomain domain, CancellationToken ct = default)
        {
            return await _context.Companies
                .AnyAsync(c => c.Domain != null && c.Domain == domain, ct);
        }

        public async Task AddAsync(Company company, CancellationToken ct = default)
        {
            await _context.Companies.AddAsync(company, ct);
        }

        public void Update(Company company)
        {
            _context.Companies.Update(company);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _context.SaveChangesAsync(ct);
        }
    }
}
