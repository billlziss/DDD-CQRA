using Datum.Shared.Api;
using System.Net;

namespace ApiKeyService.API.Services;

public interface IExceptionMapper
{
    (HttpStatusCode StatusCode, ErrorResponseModel Response) Map(Exception exception);
}
