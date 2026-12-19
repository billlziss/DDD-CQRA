using Datum.Shared.Domain;
using DocumentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure.Context;

/// <summary>
/// EF Core DbContext for DocumentService.
/// Maps to existing document-related tables in the shared database.
/// </summary>
public class DocumentServiceDbContext : DbContext
{
    private readonly IDomainEventDispatcher _dispatcher;

    public DocumentServiceDbContext(
        DbContextOptions<DocumentServiceDbContext> options,
        IDomainEventDispatcher dispatcher) : base(options)
    {
        _dispatcher = dispatcher;
    }

    public DbSet<DocumentDirectory> Directories => Set<DocumentDirectory>();
    public DbSet<DirectoryFile> DirectoryFiles => Set<DirectoryFile>();
    public DbSet<DocumentDownload> DocumentDownloads => Set<DocumentDownload>();
    public DbSet<Agreement> Agreements => Set<Agreement>();
    public DbSet<DocumentOMAccess> DocumentOMAccesses => Set<DocumentOMAccess>();
    public DbSet<DocumentOMAccessHistory> DocumentOMAccessHistories => Set<DocumentOMAccessHistory>();
    public DbSet<UserPropertyRelationship> UserPropertyRelationships => Set<UserPropertyRelationship>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DocumentServiceDbContext).Assembly);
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
