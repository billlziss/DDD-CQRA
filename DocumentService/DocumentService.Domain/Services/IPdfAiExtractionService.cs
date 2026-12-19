namespace DocumentService.Domain.Services;

/// <summary>
/// Service interface for AI-powered PDF content extraction.
/// Uses OpenAI to extract structured property data from PDF documents.
/// </summary>
public interface IPdfAiExtractionService
{
    /// <summary>
    /// Extracts property information from a PDF using AI.
    /// </summary>
    Task<PropertyExtractionResult> ExtractPropertyDataAsync(Stream pdfStream, CancellationToken ct = default);
}

/// <summary>
/// Result of property data extraction from PDF.
/// </summary>
public class PropertyExtractionResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public PropertyExtractedData? Data { get; set; }
}

/// <summary>
/// Property data extracted from PDF using AI.
/// </summary>
public class PropertyExtractedData
{
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
    public string? PropertyName { get; set; }
    public string? PropertyType { get; set; }
    public string? SquareFeet { get; set; }
    public string? Occupancy { get; set; }
    public string? AskingPrice { get; set; }
    public string? Description { get; set; }
    public string? DealSize { get; set; }
    public string? Units { get; set; }
    public string? YearBuilt { get; set; }
    public string? YearRenovated { get; set; }
    public string? Stories { get; set; }
    public string? ParkingRatio { get; set; }
    public string? Acres { get; set; }
    public string? Zoning { get; set; }
    public string? Tenancy { get; set; }
    public string? Apn { get; set; }
    public string? PricePsf { get; set; }
    public List<PropertyContactInfo>? Contacts { get; set; }
}

/// <summary>
/// Contact information extracted from property PDF.
/// </summary>
public class PropertyContactInfo
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Title { get; set; }
    public string? Phone { get; set; }
    public string? License { get; set; }
}
