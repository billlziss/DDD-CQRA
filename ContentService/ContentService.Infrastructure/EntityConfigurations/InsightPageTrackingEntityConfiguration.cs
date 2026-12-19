using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightPageTrackingEntityConfiguration : IEntityTypeConfiguration<InsightPageTracking>
{
    public void Configure(EntityTypeBuilder<InsightPageTracking> builder)
    {
        // HasTrigger instructs EF Core not to use the OUTPUT clause on INSERT/UPDATE,
        // which is incompatible with SQL Server tables that have database triggers.
        builder.ToTable("InsightPageTracking", t => t.HasTrigger("InsightPageTracking_Trigger"));

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.UserId);
        builder.Property(e => e.InsightId);
        builder.Property(e => e.UserIP).HasMaxLength(100);
        builder.Property(e => e.BrowseFromMobile);
        builder.Property(e => e.DateEntered);
        builder.Property(e => e.LastModifiedAt);
        builder.Property(e => e.ConfigurationId);
        builder.Property(e => e.HostedConfigurationId);
    }
}
