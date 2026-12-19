using Microsoft.EntityFrameworkCore;
using StaticDataService.Domain.Entities;

namespace StaticDataService.Infrastructure.Context;

public class StaticDataDbContext : DbContext
{
    public StaticDataDbContext(DbContextOptions<StaticDataDbContext> options) : base(options)
    {
    }

    public DbSet<ExchangeStatus> ExchangeStatuses => Set<ExchangeStatus>();
    public DbSet<IndustryRole> IndustryRoles => Set<IndustryRole>();
    public DbSet<BrokerType> BrokerTypes => Set<BrokerType>();
    public DbSet<InvestorType> InvestorTypes => Set<InvestorType>();
    public DbSet<SpaceNeeds> SpaceNeeds => Set<SpaceNeeds>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<State> States => Set<State>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<ListingStatus> ListingStatuses => Set<ListingStatus>();
    public DbSet<BuildingClass> BuildingClasses => Set<BuildingClass>();
    public DbSet<LeaseListingType> LeaseListingTypes => Set<LeaseListingType>();
    public DbSet<RateTimePeriod> RateTimePeriods => Set<RateTimePeriod>();
    public DbSet<PropertyCondition> PropertyConditions => Set<PropertyCondition>();
    public DbSet<LeaseCategory> LeaseCategories => Set<LeaseCategory>();
    public DbSet<AcquisitionCriteriaType> AcquisitionCriteriaTypes => Set<AcquisitionCriteriaType>();
    public DbSet<AcquisitionCriteriaSubType> AcquisitionCriteriaSubTypes => Set<AcquisitionCriteriaSubType>();
    public DbSet<PreferredModule> PreferredModules => Set<PreferredModule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StaticDataDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
