using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace DocumentService.Test.Domain;

public class UserPropertyRelationshipTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateRelationship()
    {
        // Arrange
        var userId = 1;
        var propertyId = 10;
        var configurationId = 5;

        // Act
        var relationship = UserPropertyRelationship.Create(userId, propertyId, configurationId);

        // Assert
        relationship.Should().NotBeNull();
        relationship.UserId.Should().Be(userId);
        relationship.PropertyId.Should().Be(propertyId);
        relationship.ConfigurationId.Should().Be(configurationId);
        relationship.NdaSigned.Should().BeFalse();
        relationship.DdApproved.Should().BeFalse();
        relationship.DocumentRole.Should().Be("Public");
        relationship.DueDiligenceRequestStatus.Should().Be(DDRequestStatus.None);
        relationship.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void SignNda_ShouldSetNdaSignedAndUpdateRole()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);
        var docId = Guid.NewGuid().ToString();
        var pdfFileName = $"{docId}.pdf";
        var ipAddress = "192.168.1.1";

        // Act
        relationship.SignNda(docId, pdfFileName, ipAddress);

        // Assert
        relationship.NdaSigned.Should().BeTrue();
        relationship.DocId.Should().Be(docId);
        relationship.NdaPdf.Should().Be(pdfFileName);
        relationship.NdaIp.Should().Be(ipAddress);
        relationship.DocumentRole.Should().Be("om");
        relationship.NdaSignedDateTime.Should().NotBeNull();
        relationship.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void CanAccessOM_AfterSigningNda_ShouldReturnTrue()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);
        relationship.SignNda("doc1", "doc1.pdf", null);

        // Act & Assert
        relationship.CanAccessOM().Should().BeTrue();
    }

    [Fact]
    public void CanAccessOM_BeforeSigningNda_ShouldReturnFalse()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);

        // Act & Assert
        relationship.CanAccessOM().Should().BeFalse();
    }

    [Fact]
    public void RequestDueDiligence_ShouldSetRequestedStatus()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);

        // Act
        relationship.RequestDueDiligence(updatedBy: 5);

        // Assert
        relationship.DueDiligenceRequestStatus.Should().Be(DDRequestStatus.Requested);
        relationship.DdRequestedDateTime.Should().NotBeNull();
        relationship.UpdatedBy.Should().Be(5);
    }

    [Fact]
    public void ApproveDueDiligence_ShouldApproveAndUpdateRole()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);
        relationship.SignNda("doc1", "doc1.pdf", null);
        relationship.RequestDueDiligence();

        // Act
        relationship.ApproveDueDiligence(approvedBy: 99);

        // Assert
        relationship.DueDiligenceRequestStatus.Should().Be(DDRequestStatus.Approved);
        relationship.DdApproved.Should().BeTrue();
        relationship.DdApprovedByUserId.Should().Be(99);
        relationship.DocumentRole.Should().Be("Due Diligence");
        relationship.DdApprovedDateTime.Should().NotBeNull();
    }

    [Fact]
    public void CanAccessDueDiligence_AfterNdaAndApproval_ShouldReturnTrue()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);
        relationship.SignNda("doc1", "doc1.pdf", null);
        relationship.RequestDueDiligence();
        relationship.ApproveDueDiligence();

        // Act & Assert
        relationship.CanAccessDueDiligence().Should().BeTrue();
    }

    [Fact]
    public void CanAccessDueDiligence_WithNdaOnlyNoApproval_ShouldReturnFalse()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);
        relationship.SignNda("doc1", "doc1.pdf", null);

        // Act & Assert
        relationship.CanAccessDueDiligence().Should().BeFalse();
    }

    [Fact]
    public void RejectDueDiligence_ShouldResetStatus()
    {
        // Arrange
        var relationship = UserPropertyRelationship.Create(1, 10);
        relationship.RequestDueDiligence();

        // Act
        relationship.RejectDueDiligence(rejectedBy: 10);

        // Assert
        relationship.DueDiligenceRequestStatus.Should().Be(DDRequestStatus.None);
        relationship.DdApproved.Should().BeFalse();
    }
}
