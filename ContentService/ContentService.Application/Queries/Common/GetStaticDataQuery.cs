using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Common;

/// <summary>
/// Query to get all static/lookup data.
/// </summary>
public class GetStaticDataQuery : IRequest<Result<StaticDataResponseModel>>
{
}
