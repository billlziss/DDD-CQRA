namespace AuthService.Application.Models.Password;

public class PasswordResponse
{
    public int HttpStatusCode { get; set; } = 200;
    public string Status { get; set; } = "success"; // "success" | "failed"
    public string Message { get; set; } = string.Empty;
    public object Errors { get; set; } = Array.Empty<string>();
    public object Data { get; set; } = Array.Empty<string>();

    // Some endpoints include these flags
    public int? Account { get; set; }
    public bool? IsDesabled { get; set; } // misspelling from datum_child_api
    public bool? Block { get; set; }
    public int? Count { get; set; }
    public bool? RemoveResend { get; set; }
    public int? Step { get; set; }
    public string? Email { get; set; }

    public static PasswordResponse Ok(string message, object? data = null)
        => new()
        {
            Status = "success",
            Message = message,
            Data = data ?? Array.Empty<string>()
        };

    public static PasswordResponse Fail(string message, int httpStatusCode = 200, object? errors = null)
        => new()
        {
            Status = "failed",
            Message = message,
            HttpStatusCode = httpStatusCode,
            Errors = errors ?? Array.Empty<string>(),
            Data = Array.Empty<string>()
        };
}



