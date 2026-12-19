namespace Datum.Shared.Api;

public class Result<T>
{
    private Result(bool isSuccess, T? value, string? error, ResultErrorType? errorType)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }

    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public ResultErrorType? ErrorType { get; }

    public static Result<T> Success(T value) => new(true, value, null, null);

    public static Result<T> Failure(string error, ResultErrorType type = ResultErrorType.Validation) =>
        new(false, default, error, type);

    public static Result<T> NotFound(string error) => new(false, default, error, ResultErrorType.NotFound);
    public static Result<T> Conflict(string error) => new(false, default, error, ResultErrorType.Conflict);
    public static Result<T> Forbidden(string error) => new(false, default, error, ResultErrorType.Forbidden);
    public static Result<T> Unauthorized(string error) => new(false, default, error, ResultErrorType.Unauthorized);
    public static Result<T> ExternalServiceError(string error) => new(false, default, error, ResultErrorType.ExternalService);
}
