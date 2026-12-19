using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DocumentService.Application.Queries.Agreement;

/// <summary>
/// Query to get agreement/NDA details for a user and property.
/// </summary>
public class GetAgreementQuery : IRequest<Result<AgreementDetailsResponse>>
{
    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public bool IncludePdfUrl { get; set; } = true;
}

public class AgreementDetailsResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public string? DocId { get; set; }
    public string? PdfFileName { get; set; }
    public string? PdfUrl { get; set; }
    public string? IpAddress { get; set; }
    public string? UserEmail { get; set; }
    public DateTime SignedAt { get; set; }
}

public class GetAgreementQueryHandler : IRequestHandler<GetAgreementQuery, Result<AgreementDetailsResponse>>
{
    private readonly IAgreementRepository _agreementRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;

    public GetAgreementQueryHandler(
        IAgreementRepository agreementRepository,
        IBlobStorageService blobStorageService,
        IConfiguration configuration)
    {
        _agreementRepository = agreementRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
    }

    public async Task<Result<AgreementDetailsResponse>> Handle(GetAgreementQuery request, CancellationToken ct)
    {
        var agreement = await _agreementRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        if (agreement == null)
        {
            return Result<AgreementDetailsResponse>.NotFound("Agreement not found");
        }

        var response = new AgreementDetailsResponse
        {
            Id = agreement.Id.Value,
            UserId = agreement.UserId,
            PropertyId = agreement.PropertyId,
            DocId = agreement.DocId,
            PdfFileName = agreement.PdfFileName,
            IpAddress = agreement.IpAddress,
            UserEmail = agreement.UserEmail,
            SignedAt = agreement.CreatedAt
        };

        // Generate SAS URL for PDF download
        if (request.IncludePdfUrl && !string.IsNullOrEmpty(agreement.DocId) && !string.IsNullOrEmpty(agreement.PdfFileName))
        {
            var containerName = _configuration["AzureStorage:AgreementContainer"] ?? "agreements";
            var blobPath = $"PropertyCASignedDocuments/{agreement.DocId}/{agreement.PdfFileName}";
            response.PdfUrl = await _blobStorageService.GetSasUrlAsync(
                containerName,
                blobPath,
                TimeSpan.FromHours(1),
                ct);
        }

        return Result<AgreementDetailsResponse>.Success(response);
    }
}
