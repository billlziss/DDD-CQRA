namespace Datum.Shared.Api;

/// <summary>
/// Standard API error detail for unified response format
/// </summary>
public class ApiError
{
    /// <summary>
    /// Field name that caused the error (if applicable)
    /// </summary>
    public string? Field { get; set; }

    /// <summary>
    /// Error code for programmatic handling
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Human-readable error description
    /// </summary>
    public string? Description { get; set; }

    public ApiError() { }

    public ApiError(string? field, string? code, string? description)
    {
        Field = field;
        Code = code;
        Description = description;
    }
}
