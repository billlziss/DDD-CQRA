using ApiKeyService.API.Services;

namespace ApiKeyService.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IExceptionMapper _exceptionMapper;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IExceptionMapper exceptionMapper)
    {
        _next = next;
        _logger = logger;
        _exceptionMapper = exceptionMapper;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log validation and payload rejections for monitoring without causing disruption
            if (ex is FluentValidation.ValidationException validationEx)
            {
                _logger.LogWarning(
                    "Request validation failed. Path: {Path}, Errors: {Errors}",
                    context.Request.Path,
                    string.Join("; ", validationEx.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")));
            }
            else if (ex is BadHttpRequestException badRequestEx && badRequestEx.StatusCode == 413)
            {
                _logger.LogWarning(
                    "Request rejected: payload too large. Path: {Path}, StatusCode: {StatusCode}",
                    context.Request.Path,
                    badRequestEx.StatusCode);
            }
            else
            {
                _logger.LogError(ex, "An unhandled exception occurred");
            }

            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorResponse) = _exceptionMapper.Map(exception);

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        return context.Response.WriteAsJsonAsync(errorResponse);
    }
}

