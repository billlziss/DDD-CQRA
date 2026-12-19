using DocumentService.Domain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DocumentService.Infrastructure.Services;

/// <summary>
/// OpenAI-powered PDF content extraction service.
/// Extracts structured property data from PDF documents using GPT-4.
/// </summary>
public class OpenAiPdfExtractionService : IPdfAiExtractionService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenAiPdfExtractionService> _logger;
    private readonly string _apiKey;
    private readonly string _model;

    private const string OpenAiEndpoint = "https://api.openai.com/v1/chat/completions";

    public OpenAiPdfExtractionService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<OpenAiPdfExtractionService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        _apiKey = configuration["OpenAI:ApiKey"]
            ?? throw new InvalidOperationException("OpenAI:ApiKey is not configured");

        _model = configuration["OpenAI:Model"] ?? "gpt-4-turbo";
    }

    public async Task<PropertyExtractionResult> ExtractPropertyDataAsync(Stream pdfStream, CancellationToken ct = default)
    {
        try
        {
            // Extract text from PDF
            var pdfText = await ExtractTextFromPdfAsync(pdfStream, ct);

            if (string.IsNullOrWhiteSpace(pdfText))
            {
                return new PropertyExtractionResult
                {
                    Success = false,
                    ErrorMessage = "Could not extract text from PDF"
                };
            }

            // Call OpenAI to extract structured data
            var extractedData = await CallOpenAiForExtractionAsync(pdfText, ct);

            if (extractedData == null)
            {
                return new PropertyExtractionResult
                {
                    Success = false,
                    ErrorMessage = "Failed to extract property data from PDF content"
                };
            }

            return new PropertyExtractionResult
            {
                Success = true,
                Data = extractedData
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PDF extraction failed");
            return new PropertyExtractionResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    private async Task<string> ExtractTextFromPdfAsync(Stream pdfStream, CancellationToken ct)
    {
        // Note: In production, use a PDF parsing library like PdfPig or iTextSharp
        // For now, we'll read the stream as-is (works for text-based PDFs)
        // A proper implementation would use a library to extract text

        using var reader = new StreamReader(pdfStream, Encoding.UTF8, leaveOpen: true);
        var content = await reader.ReadToEndAsync(ct);

        // Basic cleanup of PDF content
        // In production, replace this with proper PDF text extraction
        _logger.LogWarning("PDF text extraction is using basic implementation. Consider using PdfPig or similar library.");

        return content;
    }

    private async Task<PropertyExtractedData?> CallOpenAiForExtractionAsync(string pdfContent, CancellationToken ct)
    {
        var systemPrompt = @"You are a property data extraction assistant. Extract property information from the provided document text and return it as JSON.

Extract the following fields if present:
- address: Street address without city, state
- city: City name
- state: State name
- zipCode: ZIP code
- country: Country name
- propertyName: Property name
- propertyType: Property type (Office, Retail, Industrial, etc.)
- squareFeet: Square footage
- occupancy: Occupancy rate
- askingPrice: Asking price
- description: Property description/overview
- dealSize: Deal size
- units: Number of units
- yearBuilt: Year built
- yearRenovated: Year renovated
- stories: Number of stories
- parkingRatio: Parking ratio
- acres: Acreage
- zoning: Zoning information
- tenancy: Tenancy type
- apn: APN number
- pricePsf: Price per square foot
- contacts: Array of contact objects with name, email, title, phone, license

Return only valid JSON, no markdown or explanation.";

        var userPrompt = $"Extract property information from this document:\n\n{TruncateText(pdfContent, 10000)}";

        var requestBody = new
        {
            model = _model,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0,
            max_tokens = 2048,
            response_format = new { type = "json_object" }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, OpenAiEndpoint);
        request.Headers.Add("Authorization", $"Bearer {_apiKey}");
        request.Content = JsonContent.Create(requestBody);

        var response = await _httpClient.SendAsync(request, ct);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("OpenAI API error: {StatusCode} - {Error}", response.StatusCode, error);
            return null;
        }

        var responseContent = await response.Content.ReadFromJsonAsync<OpenAiResponse>(cancellationToken: ct);
        var jsonContent = responseContent?.Choices?.FirstOrDefault()?.Message?.Content;

        if (string.IsNullOrEmpty(jsonContent))
        {
            return null;
        }

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<PropertyExtractedData>(jsonContent, options);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse OpenAI response as PropertyExtractedData");
            return null;
        }
    }

    private static string TruncateText(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;

        return text[..maxLength] + "...";
    }

    private class OpenAiResponse
    {
        [JsonPropertyName("choices")]
        public List<Choice>? Choices { get; set; }
    }

    private class Choice
    {
        [JsonPropertyName("message")]
        public Message? Message { get; set; }
    }

    private class Message
    {
        [JsonPropertyName("content")]
        public string? Content { get; set; }
    }
}
