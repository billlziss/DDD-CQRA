namespace PropertyService.Application.Models;

/// <summary>
/// Request model for property inquiry requests (closed listing inquiry).
/// Matches datum_child_api POST /v1/request-inquire.
/// </summary>
public class RequestInquireRequestModel
{
    public int PropertyId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WorkPhone { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

