using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using Datum.Shared.Domain;
using Microsoft.EntityFrameworkCore;

namespace ApiKeyService.Infrastructure.Context;

public class ApiKeyServiceDbContext : DbContext, ISaveChanges
{
    private readonly IDomainEventDispatcher _dispatcher;

    public ApiKeyServiceDbContext(
        DbContextOptions<ApiKeyServiceDbContext> options,
        IDomainEventDispatcher dispatcher) : base(options)
    {
        _dispatcher = dispatcher;
    }

    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<ScopeAction> ScopeActions => Set<ScopeAction>();
    public DbSet<ScopeResource> ScopeResources => Set<ScopeResource>();
    public DbSet<ScopeDefinition> ScopeDefinitions => Set<ScopeDefinition>();
    public DbSet<EndpointScopeMapping> EndpointScopeMappings => Set<EndpointScopeMapping>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApiKeyServiceDbContext).Assembly);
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
        if (domainEvents.Any())
        {
            await _dispatcher.DispatchAsync(domainEvents, ct);
        }

        return result;
    }
}

