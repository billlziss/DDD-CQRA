using Datum.Shared.Api;
using Datum.Shared.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.Net;

namespace ApiKeyService.API.Services;

public sealed class ExceptionMapper : IExceptionMapper
{
    private readonly IWebHostEnvironment _environment;

    public ExceptionMapper(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public (HttpStatusCode StatusCode, ErrorResponseModel Response) Map(Exception exception)
    {
        return exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                new ErrorResponseModel(
                    FormatValidationErrors(validationEx),
                    ErrorType: ResultErrorType.Validation)),

            DomainException domainEx => (
                HttpStatusCode.BadRequest,
                new ErrorResponseModel(domainEx.Message, ErrorType: ResultErrorType.Validation)),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                new ErrorResponseModel("Unauthorized")),

            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                new ErrorResponseModel("Resource not found", ErrorType: ResultErrorType.NotFound)),

            OperationCanceledException => (
                HttpStatusCode.BadRequest,
                new ErrorResponseModel("Request was cancelled")),

            BadHttpRequestException badReq when badReq.StatusCode == 413 => (
                HttpStatusCode.PayloadTooLarge,
                new ErrorResponseModel("Request body exceeds the maximum allowed size.", ErrorType: ResultErrorType.Validation)),

            InvalidOperationException invalidOpEx => (
                HttpStatusCode.InternalServerError,
                new ErrorResponseModel(
                    invalidOpEx.Message,
                    ErrorType: ResultErrorType.Validation,
                    Details: _environment.IsDevelopment() ? new Dictionary<string, object> { { "stackTrace", invalidOpEx.StackTrace ?? "" } } : null)),
            
            DbUpdateException dbEx when dbEx.InnerException != null => (
                HttpStatusCode.InternalServerError,
                new ErrorResponseModel(
                    _environment.IsDevelopment() ? $"{dbEx.Message} Inner: {dbEx.InnerException.Message}" : "An error occurred while saving data",
                    Details: _environment.IsDevelopment() ? new Dictionary<string, object> { { "exceptionType", dbEx.GetType().Name }, { "innerException", dbEx.InnerException.GetType().Name }, { "innerMessage", dbEx.InnerException.Message }, { "stackTrace", dbEx.StackTrace ?? "" } } : null)),

            _ => (
                HttpStatusCode.InternalServerError,
                new ErrorResponseModel(
                    _environment.IsDevelopment() ? exception.Message : "An error occurred while processing your request",
                    Details: _environment.IsDevelopment() ? new Dictionary<string, object> { { "exceptionType", exception.GetType().Name }, { "stackTrace", exception.StackTrace ?? "" } } : null))
        };
    }

    private static string FormatValidationErrors(ValidationException validationEx)
    {
        if (!validationEx.Errors.Any())
        {
            // Remove "Validation failed: \r\n" prefix and clean up the message
            return validationEx.Message
                .Replace("Validation failed: \r\n", "")
                .Replace("Validation failed:", "")
                .Trim();
        }

        // Format errors as a clean list: "PropertyName: ErrorMessage"
        var errorMessages = validationEx.Errors
            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
            .ToList();

        return string.Join(" ", errorMessages);
    }
}
