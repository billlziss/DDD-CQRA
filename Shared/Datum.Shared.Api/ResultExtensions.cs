using Datum.Shared.Api.Exceptions;

namespace Datum.Shared.Api;

public static class ResultExtensions
{
    public static void ThrowOnFailure<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return;

        var message = result.Error ?? "An error occurred";
        throw result.ErrorType switch
        {
            ResultErrorType.NotFound => new NotFoundException(message),
            ResultErrorType.Forbidden => new ForbiddenException(message),
            ResultErrorType.Unauthorized => new UnauthorizedAccessException(message),
            ResultErrorType.Conflict => new ConflictException(message),
            ResultErrorType.ExternalService => new ExternalServiceException(message),
            _ => new BadRequestException(message)
        };
    }
}
