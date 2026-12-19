using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the UserPropertyRelationship entity.
/// Maps to WPOsdUserPropertiesRelations table.
/// </summary>
public class UserPropertyRelationshipEntityConfiguration : IEntityTypeConfiguration<UserPropertyRelationship>
{
    public void Configure(EntityTypeBuilder<UserPropertyRelationship> builder)
    {
        builder.ToTable("WPOsdUserPropertiesRelations");

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? UserPropertyRelationshipId.Create() : UserPropertyRelationshipId.From(value))
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).Metadata.SetBeforeSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.PropertyId).IsRequired();
        builder.Property(x => x.DocId).HasMaxLength(100);

        // NDA fields
        builder.Property(x => x.NdaSigned).HasColumnName("NDASigned");
        builder.Property(x => x.NdaSignedDateTime).HasColumnName("NDASignedDateTime");
        builder.Property(x => x.NdaPdf).HasColumnName("NDAPDF").HasMaxLength(500);
        builder.Property(x => x.NdaIp).HasColumnName("NDAIP").HasMaxLength(50);

        // Due Diligence fields
        builder.Property(x => x.DueDiligenceRequestStatus)
            .HasColumnName("DuediligenceRequestStatus")
            .HasConversion<int>()
            .HasDefaultValue(DDRequestStatus.None);
        builder.Property(x => x.DdApproved).HasColumnName("DDApproved");

        builder.Property(x => x.DocumentRole).HasMaxLength(50).HasDefaultValue("Public");
        builder.Property(x => x.ConfigurationId);

        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.CreatedAt).HasColumnName("CreatedDate");
        builder.Property(x => x.UpdatedAt).HasColumnName("ModifiedDate");

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => new { x.UserId, x.PropertyId }).IsUnique();
        builder.HasIndex(x => x.DueDiligenceRequestStatus);
    }
}
