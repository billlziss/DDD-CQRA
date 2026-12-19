namespace Datum.Shared.Api;

public record ErrorResponseModel(
    string Message,
    string? ErrorCode = null,
    ResultErrorType? ErrorType = null,
    Dictionary<string, object>? Details = null
);
