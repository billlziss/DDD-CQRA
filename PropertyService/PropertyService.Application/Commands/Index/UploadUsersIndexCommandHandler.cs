using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;
using PropertyService.Domain.Interfaces;

namespace PropertyService.Application.Commands.Index;

public class UploadUsersIndexCommandHandler : IRequestHandler<UploadUsersIndexCommand, Result<IndexUploadResult>>
{
    private readonly IAzureSearchIndexService _indexService;
    private readonly ILogger<UploadUsersIndexCommandHandler> _logger;

    public UploadUsersIndexCommandHandler(
        IAzureSearchIndexService indexService,
        ILogger<UploadUsersIndexCommandHandler> logger)
    {
        _indexService = indexService;
        _logger = logger;
    }

    public async Task<Result<IndexUploadResult>> Handle(UploadUsersIndexCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Starting user index upload for configuration {ConfigurationId}", request.ConfigurationId);

        var result = await _indexService.UploadUsersToIndexAsync(request.ConfigurationId, ct);

        if (!result.Success)
        {
            _logger.LogWarning("User index upload completed with failures: {ErrorMessage}", result.ErrorMessage);
            return Result<IndexUploadResult>.Failure(result.ErrorMessage ?? "Index upload failed");
        }

        _logger.LogInformation("User index upload completed: {UploadedRecords} records in {Duration}s",
            result.UploadedRecords, result.SyncDurationSeconds);

        return Result<IndexUploadResult>.Success(result);
    }
}
