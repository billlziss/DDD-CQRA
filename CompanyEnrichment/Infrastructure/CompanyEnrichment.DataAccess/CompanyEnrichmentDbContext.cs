using CompanyEnrichment.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CompanyEnrichment.DataAccess
{
    public class CompanyEnrichmentDbContext : DbContext
    {
        private readonly IDomainEventDispatcher? _dispatcher;

        public CompanyEnrichmentDbContext(
            DbContextOptions<CompanyEnrichmentDbContext> options,
            IDomainEventDispatcher? dispatcher = null) : base(options)
        {
            _dispatcher = dispatcher;
        }

        public DbSet<Company> Companies => Set<Company>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyEnrichmentDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            // Collect domain events before saving
            var aggregatesWithEvents = ChangeTracker.Entries<IAggregateRoot>()
                .Where(e => e.Entity.DomainEvents.Any())
                .Select(e => e.Entity)
                .ToList();

            var domainEvents = aggregatesWithEvents
                .SelectMany(a => a.DomainEvents)
                .ToList();

            // Clear events before save to avoid re-processing
            aggregatesWithEvents.ForEach(a => a.ClearDomainEvents());

            var result = await base.SaveChangesAsync(ct);

            // Dispatch events after successful save
            if (_dispatcher is not null && domainEvents.Any())
            {
                await _dispatcher.DispatchAsync(domainEvents, ct);
            }

            return result;
        }
}
