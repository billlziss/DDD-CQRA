using CompanyEnrichment.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using FluentValidation;

namespace CompanyEnrichment.API.Middleware
{
    public sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (Exception ex) { await HandleExceptionAsync(context, ex); }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, message) = exception switch
            {
                FluentValidation.ValidationException vex => (400, string.Join("; ", vex.Errors.Select(e => e.ErrorMessage))),
                DomainValidationException dex => (400, dex.Message),
                CompanyNotFoundException nex => (404, nex.Message),
                DuplicateCompanyException dup => (409, dup.Message),
                _ => (500, "An unexpected error occurred")
            };

            _logger.LogError(exception, "Request failed with {StatusCode}", statusCode);

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = message, traceId = Activity.Current?.Id });
        }
    }
}
