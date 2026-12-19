using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserDirectoryService.Infrastructure.Entities;

namespace UserDirectoryService.Infrastructure.Configurations;

/// <summary>
/// EF Core configuration for UserReadModel.
/// Maps to the existing Users table in the shared datum_api database.
/// Key schema details:
///   - "Username" column (lowercase 'n') maps to UserName property
///   - Table has trigger trg_Users_To_UserWatermark (tell EF not to use OUTPUT clause)
/// </summary>
public class UserReadModelConfiguration : IEntityTypeConfiguration<UserReadModel>
{
    public void Configure(EntityTypeBuilder<UserReadModel> builder)
    {
        builder.ToTable("Users", t => t.HasTrigger("trg_Users_To_UserWatermark"));
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserName)
            .HasColumnName("Username")
            .HasMaxLength(256)
            .HasColumnType("nvarchar(256)");

        builder.Property(u => u.FirstName).HasColumnType("varchar(50)");
        builder.Property(u => u.LastName).HasColumnType("varchar(50)");

        builder.Property(u => u.Email)
            .HasMaxLength(256)
            .HasColumnType("varchar(255)");

        builder.Property(u => u.Title);
        builder.Property(u => u.ProfileImage);
        builder.Property(u => u.Bio);
        builder.Property(u => u.LinkedIn);
        builder.Property(u => u.IsWebsiteVisibility);
        builder.Property(u => u.DisplayOrder);
        builder.Property(u => u.AdminTypeId);
        builder.Property(u => u.EntityStatusId);
        builder.Property(u => u.ConfigurationId);
        builder.Property(u => u.IsSuperAuthorizedAccount);
    }
}
