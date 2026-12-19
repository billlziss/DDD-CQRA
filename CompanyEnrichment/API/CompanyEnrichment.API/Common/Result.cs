namespace CompanyEnrichment.API.Common;

public class Result<T>
{
    private Result(bool isSuccess, T? value, string? error, ResultErrorType? errorType)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }
    public string? Error { get; }

    public ResultErrorType? ErrorType { get; }

    public bool IsSuccess { get; }
    
    public T? Value { get; }
    

    public static Result<T> Success(T value) => new(true, value, null, null);

    public static Result<T> Failure(string error, ResultErrorType type = ResultErrorType.Validation) =>
        new(false, default, error, type);
    
    public static Result<T> NotFound(string error) => new(false, default, error, ResultErrorType.NotFound);
    
    public static Result<T> Conflict(string error) => new(false, default, error, ResultErrorType.Conflict);
}
