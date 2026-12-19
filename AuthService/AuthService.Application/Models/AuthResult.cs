namespace AuthService.Application.Models;

public class AuthResult<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Error { get; set; }
    public int StatusCode { get; set; } = 200;

    public static AuthResult<T> Ok(T data) => new()
    {
        Success = true,
        Data = data,
        StatusCode = 200
    };

    public static AuthResult<T> Fail(string error, int statusCode = 400) => new()
    {
        Success = false,
        Error = error,
        StatusCode = statusCode
    };

    public static AuthResult<T> Unauthorized(string error) => new()
    {
        Success = false,
        Error = error,
        StatusCode = 401
    };

    public static AuthResult<T> NotFound(string error) => new()
    {
        Success = false,
        Error = error,
        StatusCode = 404
    };

    public static AuthResult<T> BadRequest(string error) => new()
    {
        Success = false,
        Error = error,
        StatusCode = 400
    };

    public static AuthResult<T> Forbidden(string error) => new()
    {
        Success = false,
        Error = error,
        StatusCode = 403
    };
}

