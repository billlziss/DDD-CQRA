using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using Datum.Shared.Domain;
using Datum.Shared.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Context;

/// <summary>
/// EF Core DbContext for PropertyService.
/// Maps to existing Property table and related tables in the shared database.
/// </summary>
public class PropertyServiceDbContext : DbContext
{
    private readonly IDomainEventDispatcher _dispatcher;

    public PropertyServiceDbContext(
        DbContextOptions<PropertyServiceDbContext> options,
        IDomainEventDispatcher dispatcher) : base(options)
    {
        _dispatcher = dispatcher;
    }

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<FavoriteProperty> FavoriteProperties => Set<FavoriteProperty>();
    public DbSet<PropertyPageView> PropertyPageViews => Set<PropertyPageView>();
    public DbSet<PropertyAddress> PropertyAddresses => Set<PropertyAddress>();
    public DbSet<PropertyFinancialDetails> PropertyFinancialDetails => Set<PropertyFinancialDetails>();
    public DbSet<PropertyAgent> PropertyAgents => Set<PropertyAgent>();
    public DbSet<ListingPageAccess> ListingPageAccesses => Set<ListingPageAccess>();
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();
    public DbSet<PropertyListingSetting> PropertyListingSettings => Set<PropertyListingSetting>();
    public DbSet<DocumentVaultListingPageAccess> DocumentVaultListingPageAccesses => Set<DocumentVaultListingPageAccess>();
    
    // PropertyService-owned agent support tables
    public DbSet<UserLicense> UserLicenses => Set<UserLicense>();
    public DbSet<TeamSubCategory> TeamSubCategories => Set<TeamSubCategory>();
    public DbSet<UserTeamCategory> UserTeamCategories => Set<UserTeamCategory>();
    
    // Property Highlights
    public DbSet<PropertyHighlights> PropertyHighlights => Set<PropertyHighlights>();
    
    // Tour Requests
    public DbSet<TourRequest> TourRequests => Set<TourRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PropertyServiceDbContext).Assembly);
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

