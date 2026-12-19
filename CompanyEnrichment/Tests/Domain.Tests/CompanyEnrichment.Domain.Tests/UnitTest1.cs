using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.ValueObjects;
using FluentAssertions;

namespace CompanyEnrichment.Domain.Tests;

public class CompanyTests
{
    [Fact]
    public void Create_WithValidName_ShouldCreateCompany()
    {
        // Act
        var company = Company.Create("Acme Corp");

        // Assert
        company.Should().NotBeNull();
        company.Name.Should().Be("Acme Corp");
        company.Status.Should().Be(EnrichmentStatus.Pending);
        company.Domain.Should().BeNull();
        company.EnrichmentScore.Value.Should().Be(15); // only name contributes
        company.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithDomain_ShouldSetDomain()
    {
        // Arrange
        var domain = CompanyDomain.From("acme.com");

        // Act
        var company = Company.Create("Acme Corp", domain);

        // Assert
        company.Domain.Should().NotBeNull();
        company.Domain!.Value.Should().Be("acme.com");
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        // Act
        var act = () => Company.Create("");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Company name is required*");
    }

    [Fact]
    public void Create_WithWhitespaceName_ShouldThrowArgumentException()
    {
        // Act
        var act = () => Company.Create("   ");

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_ShouldRaiseCompanyCreatedEvent()
    {
        // Act
        var company = Company.Create("Acme Corp");

        // Assert
        company.DomainEvents.Should().HaveCount(1);
        company.DomainEvents.First().Should().BeOfType<Events.CompanyCreatedEvent>();
    }

    [Fact]
    public void Create_ShouldTrimName()
    {
        // Act
        var company = Company.Create("  Acme Corp  ");

        // Assert
        company.Name.Should().Be("Acme Corp");
    }

    [Fact]
    public void ApplyEnrichment_WithFullData_ShouldUpdateAllFields()
    {
        // Arrange
        var company = Company.Create("Acme Corp");
        var enrichmentData = new EnrichmentData
        {
            LegalName = "Acme Corporation Ltd",
            Description = "A global company",
            Industry = "Technology",
            Sector = "Software",
            EmployeeCount = 500,
            EmployeeRange = "201-500",
            AnnualRevenue = new Money(10_000_000, "USD"),
            FoundedYear = 2000,
            Address = new Address { Street = "123 Main St", City = "New York", Country = "US" },
            LogoUrl = "https://acme.com/logo.png",
            Phone = "+1-555-0100",
            Source = "DataScout"
        };

        // Act
        company.ApplyEnrichment(enrichmentData);

        // Assert
        company.Status.Should().Be(EnrichmentStatus.Enriched);
        company.LegalName.Should().Be("Acme Corporation Ltd");
        company.Description.Should().Be("A global company");
        company.Industry.Should().Be("Technology");
        company.Sector.Should().Be("Software");
        company.EmployeeCount.Should().Be(500);
        company.AnnualRevenue.Should().NotBeNull();
        company.FoundedYear.Should().Be(2000);
        company.LogoUrl.Should().Be("https://acme.com/logo.png");
        company.Phone.Should().Be("+1-555-0100");
        company.EnrichmentSource.Should().Be("DataScout");
        company.EnrichedAt.Should().NotBeNull();
        company.LastRefreshedAt.Should().NotBeNull();
        company.EnrichmentScore.Value.Should().BeGreaterThan(0);
    }

    [Fact]
    public void ApplyEnrichment_WithNullData_ShouldThrowArgumentNullException()
    {
        // Arrange
        var company = Company.Create("Acme Corp");

        // Act
        var act = () => company.ApplyEnrichment(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ApplyEnrichment_ShouldRaiseCompanyEnrichedEvent()
    {
        // Arrange
        var company = Company.Create("Acme Corp");
        company.ClearDomainEvents();
        var enrichmentData = new EnrichmentData { Source = "DataScout" };

        // Act
        company.ApplyEnrichment(enrichmentData);

        // Assert
        company.DomainEvents.Should().HaveCount(1);
        company.DomainEvents.First().Should().BeOfType<Events.CompanyEnrichedEvent>();
    }

    [Fact]
    public void MarkEnrichmentFailed_ShouldSetFailedStatus()
    {
        // Arrange
        var company = Company.Create("Acme Corp");
        company.ClearDomainEvents();

        // Act
        company.MarkEnrichmentFailed("Provider unavailable");

        // Assert
        company.Status.Should().Be(EnrichmentStatus.Failed);
        company.DomainEvents.Should().HaveCount(1);
        company.DomainEvents.First().Should().BeOfType<Events.EnrichmentFailedEvent>();
    }

    [Fact]
    public void RequestRefresh_AfterEnrichment_ShouldSetRefreshPendingStatus()
    {
        // Arrange
        var company = Company.Create("Acme Corp");
        company.ApplyEnrichment(new EnrichmentData { Source = "DataScout" });
        company.ClearDomainEvents();

        // Act
        company.RequestRefresh();

        // Assert
        company.Status.Should().Be(EnrichmentStatus.RefreshPending);
        company.DomainEvents.Should().HaveCount(1);
        company.DomainEvents.First().Should().BeOfType<Events.EnrichmentRefreshRequestedEvent>();
    }

    [Fact]
    public void RequestRefresh_WhenStatusIsPending_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var company = Company.Create("Acme Corp");

        // Act
        var act = () => company.RequestRefresh();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*hasn't been enriched yet*");
    }

    [Fact]
    public void NeedsRefresh_WhenLastRefreshedRecently_ShouldReturnFalse()
    {
        // Arrange
        var company = Company.Create("Acme Corp");
        company.ApplyEnrichment(new EnrichmentData { Source = "Test" });

        // Act & Assert
        company.NeedsRefresh(30).Should().BeFalse();
    }
}

public class CompanyDomainValueObjectTests
{
    [Fact]
    public void From_WithValidDomain_ShouldCreateDomain()
    {
        // Act
        var domain = CompanyDomain.From("acme.com");

        // Assert
        domain.Value.Should().Be("acme.com");
    }

    [Fact]
    public void From_WithHttpsProtocol_ShouldStripProtocol()
    {
        // Act
        var domain = CompanyDomain.From("https://acme.com");

        // Assert
        domain.Value.Should().Be("acme.com");
    }

    [Fact]
    public void From_WithWwwPrefix_ShouldStripWww()
    {
        // Act
        var domain = CompanyDomain.From("www.acme.com");

        // Assert
        domain.Value.Should().Be("acme.com");
    }

    [Fact]
    public void From_WithUppercase_ShouldNormalizeToLowercase()
    {
        // Act
        var domain = CompanyDomain.From("ACME.COM");

        // Assert
        domain.Value.Should().Be("acme.com");
    }

    [Fact]
    public void From_WithEmptyString_ShouldThrowArgumentException()
    {
        // Act
        var act = () => CompanyDomain.From("");

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void From_WithNoDot_ShouldThrowException()
    {
        // Act
        var act = () => CompanyDomain.From("nodotdomain");

        // Assert
        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Equality_SameDomain_ShouldBeEqual()
    {
        // Arrange
        var d1 = CompanyDomain.From("acme.com");
        var d2 = CompanyDomain.From("ACME.COM");

        // Assert
        d1.Should().Be(d2);
    }

    [Fact]
    public void Equality_DifferentDomains_ShouldNotBeEqual()
    {
        // Arrange
        var d1 = CompanyDomain.From("acme.com");
        var d2 = CompanyDomain.From("other.com");

        // Assert
        d1.Should().NotBe(d2);
    }
}

public class EnrichmentScoreTests
{
    [Fact]
    public void From_WithZero_ShouldReturnZeroScore()
    {
        var score = EnrichmentScore.From(0);
        score.Value.Should().Be(0);
    }

    [Fact]
    public void From_WithNegativeValue_ShouldClampToZero()
    {
        var score = EnrichmentScore.From(-10);
        score.Value.Should().Be(0);
    }

    [Fact]
    public void From_WithValueExceedingMax_ShouldClampToMax()
    {
        var score = EnrichmentScore.From(200);
        score.Value.Should().Be(EnrichmentScore.MaxScore);
    }

    [Fact]
    public void Calculate_WithNameOnly_ShouldReturn15()
    {
        var company = Company.Create("Acme Corp");
        company.EnrichmentScore.Value.Should().Be(15);
    }

    [Fact]
    public void Calculate_WithNameAndDomain_ShouldReturn30()
    {
        var company = Company.Create("Acme Corp", CompanyDomain.From("acme.com"));
        company.EnrichmentScore.Value.Should().Be(30);
    }
}