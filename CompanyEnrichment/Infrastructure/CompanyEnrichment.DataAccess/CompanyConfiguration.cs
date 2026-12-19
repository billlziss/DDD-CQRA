using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CompanyEnrichment.Domain;
using CompanyEnrichment.Domain.ValueObjects;
using CompanyEnrichment.Domain.DomainObjects;

namespace CompanyEnrichment.DataAccess
{
    public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("Companies");

            builder.HasKey(c => c.Id);

            // Value Object conversions
            builder.Property(c => c.Id)
                .HasConversion(
                    id => id.Value,
                    value => CompanyId.From(value))
                .HasColumnName("Id");

            builder.Property(c => c.Domain)
                .HasConversion(
                    d => d == null ? null : d.Value,
                    value => value == null ? null : CompanyDomain.From(value))
                .HasMaxLength(255);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(c => c.LegalName)
                .HasMaxLength(500);

            builder.Property(c => c.Description)
                .HasMaxLength(4000);

            builder.Property(c => c.Industry)
                .HasMaxLength(200);

            builder.Property(c => c.Sector)
                .HasMaxLength(200);

            builder.Property(c => c.EmployeeRange)
                .HasMaxLength(50);

            builder.Property(c => c.LogoUrl)
                .HasMaxLength(2000);

            builder.Property(c => c.Phone)
                .HasMaxLength(50);

            builder.Property(c => c.EnrichmentSource)
                .HasMaxLength(100);

            // EnrichmentScore value object
            builder.Property(c => c.EnrichmentScore)
                .HasConversion(
                    score => score.Value,
                    value => EnrichmentScore.From(value))
                .HasColumnName("EnrichmentScore");

            // Status enum
            builder.Property(c => c.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            // Address owned entity (stored in same table)
            builder.OwnsOne(c => c.Address, address =>
            {
                address.Property(a => a.Street).HasColumnName("AddressStreet").HasMaxLength(500);
                address.Property(a => a.City).HasColumnName("AddressCity").HasMaxLength(200);
                address.Property(a => a.State).HasColumnName("AddressState").HasMaxLength(100);
                address.Property(a => a.PostalCode).HasColumnName("AddressPostalCode").HasMaxLength(20);
                address.Property(a => a.Country).HasColumnName("AddressCountry").HasMaxLength(100);
            });

            // SocialProfiles owned entity
            builder.OwnsOne(c => c.SocialProfiles, social =>
            {
                social.Property(s => s.LinkedIn).HasColumnName("SocialLinkedIn").HasMaxLength(500);
                social.Property(s => s.Twitter).HasColumnName("SocialTwitter").HasMaxLength(500);
                social.Property(s => s.Facebook).HasColumnName("SocialFacebook").HasMaxLength(500);
                social.Property(s => s.Crunchbase).HasColumnName("SocialCrunchbase").HasMaxLength(500);
            });

            // Money complex type for AnnualRevenue
            builder.OwnsOne(c => c.AnnualRevenue, money =>
            {
                money.Property(m => m.Amount).HasColumnName("AnnualRevenueAmount").HasPrecision(18, 2);
                money.Property(m => m.Currency).HasColumnName("AnnualRevenueCurrency").HasMaxLength(3);
            });

            // Ignore domain events (not persisted)
            builder.Ignore(c => c.DomainEvents);

            // Indexes
            builder.HasIndex(c => c.Domain).IsUnique().HasFilter("[Domain] IS NOT NULL");
            builder.HasIndex(c => c.Name);
            builder.HasIndex(c => c.Industry);
            builder.HasIndex(c => c.Status);
            builder.HasIndex(c => c.EnrichmentScore);
            builder.HasIndex(c => c.CreatedAt);
        }
    }
}
