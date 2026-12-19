using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;
using PropertyService.Domain.Interfaces;

namespace PropertyService.Application.Commands.Index;

public class UploadPropertiesIndexCommandHandler : IRequestHandler<UploadPropertiesIndexCommand, Result<IndexUploadResult>>
{
    private readonly IAzureSearchIndexService _indexService;
    private readonly ILogger<UploadPropertiesIndexCommandHandler> _logger;

    public UploadPropertiesIndexCommandHandler(
        IAzureSearchIndexService indexService,
        ILogger<UploadPropertiesIndexCommandHandler> logger)
    {
        _indexService = indexService;
        _logger = logger;
    }

    public async Task<Result<IndexUploadResult>> Handle(UploadPropertiesIndexCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Starting property index upload for configuration {ConfigurationId}", request.ConfigurationId);

        var result = await _indexService.UploadPropertiesToIndexAsync(request.ConfigurationId, ct);

        if (!result.Success)
        {
            _logger.LogWarning("Property index upload completed with failures: {ErrorMessage}", result.ErrorMessage);
            return Result<IndexUploadResult>.Failure(result.ErrorMessage ?? "Index upload failed");
        }

        _logger.LogInformation("Property index upload completed: {UploadedRecords} records in {Duration}s",
            result.UploadedRecords, result.SyncDurationSeconds);

        return Result<IndexUploadResult>.Success(result);
    }
}
