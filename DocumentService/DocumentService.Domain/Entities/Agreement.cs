using Datum.Shared.Domain.Abstractions;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Domain.Entities;

/// <summary>
/// Represents an NDA/Confidential Agreement signed by a user for a property.
/// Maps to NDATracker table.
/// </summary>
public sealed class Agreement : Entity<AgreementId>
{
    public int UserId { get; private set; }
    public int PropertyId { get; private set; }
    public string? IpAddress { get; private set; }
    public DateTime CreatedDateTime { get; private set; }
    public bool NdaSigned { get; private set; }
    public string? DocId { get; private set; } // GUID for signed PDF
    public string? PdfFile { get; private set; } // Filename of signed PDF
    public string? EmailTo { get; private set; } // User's email at time of signing
    public int? ConfigurationId { get; private set; }
    public int? HostedConfigurationId { get; private set; }

    // Convenience properties for API compatibility
    public string? PdfFileName => PdfFile;
    public string? UserEmail => EmailTo;
    public DateTime CreatedAt => CreatedDateTime;

    private Agreement() { } // EF Core

    public static Agreement Create(
        int userId,
        int propertyId,
        string? ipAddress = null,
        string? email = null,
        int? configurationId = null,
        int? hostedConfigurationId = null)
    {
        var docId = Guid.NewGuid().ToString();
        return new Agreement
        {
            Id = AgreementId.Create(),
            UserId = userId,
            PropertyId = propertyId,
            IpAddress = ipAddress,
            NdaSigned = true,
            DocId = docId,
            EmailTo = email,
            CreatedDateTime = DateTime.UtcNow,
            ConfigurationId = configurationId,
            HostedConfigurationId = hostedConfigurationId
        };
    }

    public void SetPdfFile(string pdfFileName)
    {
        PdfFile = pdfFileName;
    }

    public void SetDocId(string docId)
    {
        DocId = docId;
    }
}
