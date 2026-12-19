using DocumentService.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocumentService.Test.Domain;

public class AgreementTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateAgreement()
    {
        // Arrange
        var userId = 1;
        var propertyId = 10;
        var ipAddress = "192.168.1.1";
        var email = "user@example.com";
        var configurationId = 5;

        // Act
        var agreement = Agreement.Create(userId, propertyId, ipAddress, email, configurationId);

        // Assert
        agreement.Should().NotBeNull();
        agreement.UserId.Should().Be(userId);
        agreement.PropertyId.Should().Be(propertyId);
        agreement.IpAddress.Should().Be(ipAddress);
        agreement.EmailTo.Should().Be(email);
        agreement.ConfigurationId.Should().Be(configurationId);
        agreement.NdaSigned.Should().BeTrue();
        agreement.DocId.Should().NotBeNullOrEmpty();
        agreement.CreatedDateTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithMinimalParameters_ShouldCreateAgreement()
    {
        // Act
        var agreement = Agreement.Create(1, 10);

        // Assert
        agreement.UserId.Should().Be(1);
        agreement.PropertyId.Should().Be(10);
        agreement.IpAddress.Should().BeNull();
        agreement.EmailTo.Should().BeNull();
        agreement.ConfigurationId.Should().BeNull();
        agreement.NdaSigned.Should().BeTrue();
    }

    [Fact]
    public void Create_ShouldGenerateUniqueDocId()
    {
        // Act
        var agreement1 = Agreement.Create(1, 10);
        var agreement2 = Agreement.Create(2, 20);

        // Assert
        agreement1.DocId.Should().NotBe(agreement2.DocId);
    }

    [Fact]
    public void Create_DocId_ShouldBeValidGuid()
    {
        // Act
        var agreement = Agreement.Create(1, 10);

        // Assert
        Guid.TryParse(agreement.DocId, out _).Should().BeTrue();
    }

    [Fact]
    public void SetPdfFile_ShouldSetPdfFileName()
    {
        // Arrange
        var agreement = Agreement.Create(1, 10);
        var pdfFileName = "abc123.pdf";

        // Act
        agreement.SetPdfFile(pdfFileName);

        // Assert
        agreement.PdfFile.Should().Be(pdfFileName);
        agreement.PdfFileName.Should().Be(pdfFileName);
    }

    [Fact]
    public void SetDocId_ShouldOverrideDocId()
    {
        // Arrange
        var agreement = Agreement.Create(1, 10);
        var newDocId = Guid.NewGuid().ToString();

        // Act
        agreement.SetDocId(newDocId);

        // Assert
        agreement.DocId.Should().Be(newDocId);
    }

    [Fact]
    public void ConvenienceProperties_ShouldMapCorrectly()
    {
        // Arrange
        var email = "test@example.com";
        var agreement = Agreement.Create(1, 10, email: email);
        agreement.SetPdfFile("test.pdf");

        // Assert
        agreement.UserEmail.Should().Be(email);
        agreement.PdfFileName.Should().Be("test.pdf");
        agreement.CreatedAt.Should().Be(agreement.CreatedDateTime);
    }

    [Fact]
    public void Create_WithHostedConfigurationId_ShouldSetIt()
    {
        // Act
        var agreement = Agreement.Create(1, 10, hostedConfigurationId: 99);

        // Assert
        agreement.HostedConfigurationId.Should().Be(99);
    }
}
