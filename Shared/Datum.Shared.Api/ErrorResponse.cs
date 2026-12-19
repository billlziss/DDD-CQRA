namespace Datum.Shared.Api;

public sealed class ErrorResponse
{
    public string Message { get; init; } = string.Empty;
    public string? Type { get; init; }
    public string? TraceId { get; init; }
    public string? Details { get; init; }
}
