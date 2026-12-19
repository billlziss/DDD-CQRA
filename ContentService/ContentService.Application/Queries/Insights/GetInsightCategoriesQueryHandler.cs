using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

public class GetInsightCategoriesQueryHandler : IRequestHandler<GetInsightCategoriesQuery, Result<IEnumerable<string>>>
{
    private readonly IInsightRepository _insightRepository;

    public GetInsightCategoriesQueryHandler(IInsightRepository insightRepository)
    {
        _insightRepository = insightRepository;
    }

    public async Task<Result<IEnumerable<string>>> Handle(GetInsightCategoriesQuery request, CancellationToken ct)
    {
        var categories = await _insightRepository.GetCategoriesAsync(request.ConfigurationId, ct);
        return Result<IEnumerable<string>>.Success(categories);
    }
}
