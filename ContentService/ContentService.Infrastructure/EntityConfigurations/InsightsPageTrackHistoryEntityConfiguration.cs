using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightsPageTrackHistoryEntityConfiguration : IEntityTypeConfiguration<InsightsPageTrackHistory>
{
    public void Configure(EntityTypeBuilder<InsightsPageTrackHistory> builder)
    {
        builder.ToTable("InsightsPageTrackHistory", t => t.HasTrigger("InsightsPageTrackHistory_Trigger"));

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.InsightId);
        builder.Property(e => e.UserId);
        builder.Property(e => e.UserIP).HasMaxLength(100);
        builder.Property(e => e.Token).HasMaxLength(100);
        builder.Property(e => e.ConfigurationId);
        builder.Property(e => e.HostedConfigurationId);
        builder.Property(e => e.Status);
        builder.Property(e => e.CreatedBy);
        builder.Property(e => e.CreatedDate);
    }
}
