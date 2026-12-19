namespace DocumentService.Domain.Services;

/// <summary>
/// Service interface for PDF operations (agreement generation).
/// </summary>
public interface IPdfService
{
    /// <summary>
    /// Generates a signed agreement PDF with user acceptance details.
    /// </summary>
    Task<Stream> GenerateAgreementPdfAsync(
        Stream templatePdf,
        AgreementSignatureDetails signatureDetails,
        CancellationToken ct = default);
}

/// <summary>
/// Details for agreement signature.
/// </summary>
public class AgreementSignatureDetails
{
    public string UserName { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string? UserAddress { get; set; }
    public string? IpAddress { get; set; }
    public DateTime SignedAt { get; set; }
    public string? Signature { get; set; } // Base64 encoded signature image or text
    public string PropertyName { get; set; } = string.Empty;
}
