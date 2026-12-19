using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Infrastructure.Context;

public class ContentServiceDbContext : DbContext
{
    public ContentServiceDbContext(DbContextOptions<ContentServiceDbContext> options) : base(options)
    {
    }

    public DbSet<Insight> Insights => Set<Insight>();
    public DbSet<InsightImage> InsightImages => Set<InsightImage>();
    public DbSet<InsightElement> InsightElements => Set<InsightElement>();
    public DbSet<InsightElementType> InsightElementTypes => Set<InsightElementType>();
    public DbSet<InsightTag> InsightTags => Set<InsightTag>();
    public DbSet<InsightsMapping> InsightsMappings => Set<InsightsMapping>();
    public DbSet<InsightPageTracking> InsightPageTrackings => Set<InsightPageTracking>();
    public DbSet<InsightDocumentTracking> InsightDocumentTrackings => Set<InsightDocumentTracking>();
    public DbSet<InsightPageAccess> InsightPageAccess => Set<InsightPageAccess>();
    public DbSet<FeaturedInsight> FeaturedInsights => Set<FeaturedInsight>();
    public DbSet<InsightsPageTrackHistory> InsightsPageTrackHistories => Set<InsightsPageTrackHistory>();

    // Static/lookup data tables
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
    
    // Newsletter and Contact Form
    public DbSet<Newsletter> Newsletters => Set<Newsletter>();
    public DbSet<ContactFormSubmission> ContactFormSubmissions => Set<ContactFormSubmission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContentServiceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
