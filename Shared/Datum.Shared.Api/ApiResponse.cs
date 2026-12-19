namespace Datum.Shared.Api;

/// <summary>
/// Unified API response wrapper for all microservice endpoints.
/// Provides consistent JSON structure for success and error responses.
/// </summary>
/// <typeparam name="T">Type of data being returned</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Response status: "success" or "error"
    /// </summary>
    public string Status { get; set; } = "success";

    /// <summary>
    /// Human-readable message describing the result
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Response data payload (null on error)
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// List of validation or business logic errors (null on success)
    /// </summary>
    public List<ApiError>? Errors { get; set; }

    /// <summary>
    /// Creates a successful response with data
    /// </summary>
    public static ApiResponse<T> Success(T? data, string? message = null)
    {
        return new ApiResponse<T>
        {
            Status = "success",
            Message = message,
            Data = data,
            Errors = null
        };
    }

    /// <summary>
    /// Creates an error response with message and optional error list
    /// </summary>
    public static ApiResponse<T> Error(string message, List<ApiError>? errors = null)
    {
        return new ApiResponse<T>
        {
            Status = "error",
            Message = message,
            Data = default,
            Errors = errors ?? new List<ApiError>()
        };
    }

    /// <summary>
    /// Creates an error response with a single error detail
    /// </summary>
    public static ApiResponse<T> Error(string message, string? field, string? code, string? description)
    {
        return new ApiResponse<T>
        {
            Status = "error",
            Message = message,
            Data = default,
            Errors = new List<ApiError>
            {
                new ApiError(field, code, description)
            }
        };
    }

    /// <summary>
    /// Creates an error response from a Result failure
    /// </summary>
    public static ApiResponse<T> FromResult(Result<T> result, string? successMessage = null)
    {
        if (result.IsSuccess)
        {
            return Success(result.Value, successMessage);
        }

        return Error(
            result.Error ?? "An error occurred",
            errors: new List<ApiError>
            {
                new ApiError(null, result.ErrorType?.ToString(), result.Error)
            }
        );
    }
}

/// <summary>
/// Non-generic ApiResponse for endpoints that don't return data
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    /// <summary>
    /// Creates a successful response without data
    /// </summary>
    public static ApiResponse Success(string? message = null)
    {
        return new ApiResponse
        {
            Status = "success",
            Message = message,
            Data = null,
            Errors = null
        };
    }

    /// <summary>
    /// Creates an error response
    /// </summary>
    public new static ApiResponse Error(string message, List<ApiError>? errors = null)
    {
        return new ApiResponse
        {
            Status = "error",
            Message = message,
            Data = null,
            Errors = errors ?? new List<ApiError>()
        };
    }
}
