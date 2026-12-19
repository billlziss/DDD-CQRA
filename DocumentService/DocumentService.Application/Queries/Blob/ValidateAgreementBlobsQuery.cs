using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Queries.Blob;

/// <summary>
/// Query to validate agreement PDFs exist in blob storage.
/// Corresponds to BlobStorageController.index from datum_child_api.
/// </summary>
public class ValidateAgreementBlobsQuery : IRequest<Result<BlobValidationResult>>
{
    public int PageSize { get; set; } = 100;
    public int Page { get; set; } = 1;
}

public class BlobValidationResult
{
    public int TotalChecked { get; set; }
    public int Missing { get; set; }
    public List<MissingBlobInfo> MissingBlobs { get; set; } = new();
}

public class MissingBlobInfo
{
    public int PropertyId { get; set; }
    public string DocId { get; set; } = string.Empty;
    public DateTime CreatedDateTime { get; set; }
    public int UserId { get; set; }
}

public class ValidateAgreementBlobsQueryHandler : IRequestHandler<ValidateAgreementBlobsQuery, Result<BlobValidationResult>>
{
    private readonly IAgreementRepository _agreementRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ValidateAgreementBlobsQueryHandler> _logger;

    public ValidateAgreementBlobsQueryHandler(
        IAgreementRepository agreementRepository,
        IBlobStorageService blobStorageService,
        IConfiguration configuration,
        ILogger<ValidateAgreementBlobsQueryHandler> logger)
    {
        _agreementRepository = agreementRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<BlobValidationResult>> Handle(ValidateAgreementBlobsQuery request, CancellationToken ct)
    {
        var result = new BlobValidationResult();

        // Get agreements with DocIds (signed agreements)
        var agreements = await _agreementRepository.GetSignedAgreementsAsync(
            request.Page,
            request.PageSize,
            ct);

        var containerName = _configuration["AzureStorage:AgreementContainer"] ?? "agreements";

        foreach (var agreement in agreements)
        {
            if (string.IsNullOrEmpty(agreement.DocId))
                continue;

            result.TotalChecked++;

            var blobPath = $"PropertyCASignedDocuments/{agreement.DocId}";
            var exists = await _blobStorageService.ExistsAsync(containerName, blobPath, ct);

            if (!exists)
            {
                result.MissingBlobs.Add(new MissingBlobInfo
                {
                    PropertyId = agreement.PropertyId,
                    DocId = agreement.DocId,
                    CreatedDateTime = agreement.CreatedDateTime,
                    UserId = agreement.UserId
                });
            }
        }

        result.Missing = result.MissingBlobs.Count;

        _logger.LogInformation(
            "Blob validation completed: Total={Total}, Missing={Missing}",
            result.TotalChecked, result.Missing);

        return Result<BlobValidationResult>.Success(result);
    }
}
