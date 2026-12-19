using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Commands.Insights;

public class TrackInsightPageViewCommandHandler : IRequestHandler<TrackInsightPageViewCommand, Result<bool>>
{
    private readonly IInsightPageTrackingRepository _trackingRepository;

    public TrackInsightPageViewCommandHandler(IInsightPageTrackingRepository trackingRepository)
    {
        _trackingRepository = trackingRepository;
    }

    public async Task<Result<bool>> Handle(TrackInsightPageViewCommand request, CancellationToken ct)
    {
        var deviceCode = ParseDevice(request.Device);

        var tracking = InsightPageTracking.Create(
            request.InsightId,
            request.UserId,
            request.UserIP,
            deviceCode != 0,
            request.ConfigurationId,
            request.HostedConfigurationId);

        await _trackingRepository.AddAsync(tracking, ct);

        return Result<bool>.Success(true);
    }

    private static int ParseDevice(string? device)
    {
        if (string.IsNullOrEmpty(device))
            return 5;
        return int.TryParse(device, out int result) ? result : 5;
    }
}
