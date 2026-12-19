using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Datum.Shared.Api.Exceptions;

namespace Datum.Shared.Api.Filters;

public sealed class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.ExceptionHandled)
        {
            return;
        }

        var exception = context.Exception;
        var traceId = context.HttpContext.TraceIdentifier;

        ErrorResponse BuildResponse(string message, string type)
        {
            return new ErrorResponse
            {
                Message = message,
                Type = type,
                TraceId = traceId,
                Details = _environment.IsProduction() ? null : exception.ToString()
            };
        }

        switch (exception)
        {
            case BadRequestException bre:
                _logger.LogWarning(bre, "Bad request: {Message} (TraceId: {TraceId})", bre.Message, traceId);
                context.Result = new BadRequestObjectResult(
                    BuildResponse(bre.Message, nameof(BadRequestException)));
                context.ExceptionHandled = true;
                break;
            case NotFoundException nfe:
                _logger.LogWarning(nfe, "Not found: {Message} (TraceId: {TraceId})", nfe.Message, traceId);
                context.Result = new NotFoundObjectResult(
                    BuildResponse(nfe.Message, nameof(NotFoundException)));
                context.ExceptionHandled = true;
                break;
            case UnauthorizedAccessException uae:
                _logger.LogWarning(uae, "Unauthorized: {Message} (TraceId: {TraceId})", uae.Message, traceId);
                context.Result = new UnauthorizedObjectResult(
                    BuildResponse(uae.Message, nameof(UnauthorizedAccessException)));
                context.ExceptionHandled = true;
                break;
            case ForbiddenException fe:
                _logger.LogWarning(fe, "Forbidden: {Message} (TraceId: {TraceId})", fe.Message, traceId);
                context.Result = new ObjectResult(
                    BuildResponse(fe.Message, nameof(ForbiddenException)))
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                context.ExceptionHandled = true;
                break;
            case ConflictException ce:
                _logger.LogWarning(ce, "Conflict: {Message} (TraceId: {TraceId})", ce.Message, traceId);
                context.Result = new ObjectResult(
                    BuildResponse(ce.Message, nameof(ConflictException)))
                {
                    StatusCode = StatusCodes.Status409Conflict
                };
                context.ExceptionHandled = true;
                break;
            case ExternalServiceException ese:
                _logger.LogWarning(ese, "External service error: {Message} (TraceId: {TraceId})", ese.Message, traceId);
                context.Result = new ObjectResult(
                    BuildResponse(ese.Message, nameof(ExternalServiceException)))
                {
                    StatusCode = StatusCodes.Status502BadGateway
                };
                context.ExceptionHandled = true;
                break;
            default:
                _logger.LogError(exception, "Unhandled exception occurred (TraceId: {TraceId})", traceId);
                var response = BuildResponse("An unexpected error occurred.", exception.GetType().Name);
                context.Result = new ObjectResult(response)
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
                context.ExceptionHandled = true;
                break;
        }
    }
}
