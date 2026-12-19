using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Agreement;

/// <summary>
/// Command to sign a confidential agreement/NDA.
/// </summary>
public class SignAgreementCommand : IRequest<Result<SignAgreementResult>>
{
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? UserAddress { get; set; }
    public string? Signature { get; set; } // Base64 encoded or text
    public string? IpAddress { get; set; }
    public int? ConfigurationId { get; set; }
    public string? PropertyName { get; set; }
}

public class SignAgreementResult
{
    public string DocId { get; set; } = string.Empty;
    public string? PdfUrl { get; set; }
    public bool Success { get; set; }
}

public class SignAgreementCommandValidator : AbstractValidator<SignAgreementCommand>
{
    public SignAgreementCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.UserEmail).NotEmpty().EmailAddress();
    }
}

public class SignAgreementCommandHandler : IRequestHandler<SignAgreementCommand, Result<SignAgreementResult>>
{
    private readonly IAgreementRepository _agreementRepository;
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SignAgreementCommandHandler> _logger;

    public SignAgreementCommandHandler(
        IAgreementRepository agreementRepository,
        IUserPropertyRelationshipRepository relationshipRepository,
        IBlobStorageService blobStorageService,
        IConfiguration configuration,
        ILogger<SignAgreementCommandHandler> logger)
    {
        _agreementRepository = agreementRepository;
        _relationshipRepository = relationshipRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<SignAgreementResult>> Handle(SignAgreementCommand request, CancellationToken ct)
    {
        // Check if already signed
        var existingAgreement = await _agreementRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        if (existingAgreement != null)
        {
            _logger.LogInformation(
                "User already signed agreement: UserId={UserId}, PropertyId={PropertyId}",
                request.UserId, request.PropertyId);

            return Result<SignAgreementResult>.Success(new SignAgreementResult
            {
                DocId = existingAgreement.DocId ?? string.Empty,
                Success = true
            });
        }

        // Create new agreement
        var agreement = Domain.Entities.Agreement.Create(
            request.UserId,
            request.PropertyId,
            request.IpAddress,
            request.UserEmail,
            request.ConfigurationId);

        var docId = agreement.DocId!;
        var pdfFileName = $"{docId}.pdf";

        // Set PDF filename
        agreement.SetPdfFile(pdfFileName);

        // Save agreement
        await _agreementRepository.AddAsync(agreement, ct);

        // Update user-property relationship
        var relationship = await _relationshipRepository.GetOrCreateAsync(
            request.UserId,
            request.PropertyId,
            request.ConfigurationId,
            ct);

        relationship.SignNda(docId, pdfFileName, request.IpAddress);
        await _relationshipRepository.UpdateAsync(relationship, ct);

        _logger.LogInformation(
            "Agreement signed: UserId={UserId}, PropertyId={PropertyId}, DocId={DocId}",
            request.UserId, request.PropertyId, docId);

        // Generate SAS URL for the PDF (if exists)
        var containerName = _configuration["AzureStorage:AgreementContainer"] ?? "agreements";
        var blobPath = $"PropertyCASignedDocuments/{docId}/{pdfFileName}";
        var sasUrl = await _blobStorageService.GetSasUrlAsync(containerName, blobPath, TimeSpan.FromHours(1), ct);

        return Result<SignAgreementResult>.Success(new SignAgreementResult
        {
            DocId = docId,
            PdfUrl = string.IsNullOrEmpty(sasUrl) ? null : sasUrl,
            Success = true
        });
    }
}
