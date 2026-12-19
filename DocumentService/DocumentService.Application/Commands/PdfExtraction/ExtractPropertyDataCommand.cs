using Datum.Shared.Api;
using DocumentService.Domain.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.PdfExtraction;

/// <summary>
/// Command to extract property data from a PDF using AI.
/// Corresponds to PdfAiScrapController.store2 from datum_child_api.
/// </summary>
public class ExtractPropertyDataCommand : IRequest<Result<PropertyExtractedData>>
{
    public Stream PdfStream { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
}

public class ExtractPropertyDataCommandValidator : AbstractValidator<ExtractPropertyDataCommand>
{
    public ExtractPropertyDataCommandValidator()
    {
        RuleFor(x => x.PdfStream).Must(s => s != Stream.Null).WithMessage("PDF stream is required");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
    }
}

public class ExtractPropertyDataCommandHandler : IRequestHandler<ExtractPropertyDataCommand, Result<PropertyExtractedData>>
{
    private readonly IPdfAiExtractionService _extractionService;
    private readonly ILogger<ExtractPropertyDataCommandHandler> _logger;

    public ExtractPropertyDataCommandHandler(
        IPdfAiExtractionService extractionService,
        ILogger<ExtractPropertyDataCommandHandler> logger)
    {
        _extractionService = extractionService;
        _logger = logger;
    }

    public async Task<Result<PropertyExtractedData>> Handle(ExtractPropertyDataCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Extracting property data from PDF: {FileName}", request.FileName);

        var result = await _extractionService.ExtractPropertyDataAsync(request.PdfStream, ct);

        if (!result.Success)
        {
            _logger.LogWarning("PDF extraction failed: {Error}", result.ErrorMessage);
            return Result<PropertyExtractedData>.Failure(result.ErrorMessage ?? "Extraction failed");
        }

        _logger.LogInformation("Property data extracted successfully from PDF: {FileName}", request.FileName);
        return Result<PropertyExtractedData>.Success(result.Data!);
    }
}
