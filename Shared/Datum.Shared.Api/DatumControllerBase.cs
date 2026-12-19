using Microsoft.AspNetCore.Mvc;

namespace Datum.Shared.Api;

[ApiController]
[Produces("application/json")]
public abstract class DatumControllerBase : ControllerBase
{
    #region Legacy Result Methods (without unified envelope)

    protected IActionResult ToResult<T>(Result<T> result)
    {
        if (!result.IsSuccess)
        {
            return ToErrorResult(result.Error, result.ErrorType);
        }

        return result.Value is null ? NoContent() : Ok(result.Value);
    }

    protected IActionResult ToCreatedResult<T>(Result<T> result, string actionName, object? routeValues = null)
    {
        if (!result.IsSuccess)
        {
            return ToErrorResult(result.Error, result.ErrorType);
        }

        return CreatedAtAction(actionName, routeValues, result.Value);
    }

    protected IActionResult ToMessageResult<T>(Result<T> result, string successMessage)
    {
        if (!result.IsSuccess)
        {
            return ToErrorResult(result.Error, result.ErrorType);
        }

        return Ok(new { message = successMessage });
    }

    private IActionResult ToErrorResult(string? error, ResultErrorType? errorType)
    {
        var message = error ?? "An error occurred";

        return errorType switch
        {
            ResultErrorType.NotFound => NotFound(new ErrorResponseModel(message, ErrorType: errorType)),
            ResultErrorType.Forbidden => StatusCode(403, new ErrorResponseModel(message, ErrorType: errorType)),
            ResultErrorType.Unauthorized => Unauthorized(new ErrorResponseModel(message, ErrorType: errorType)),
            ResultErrorType.Conflict => Conflict(new ErrorResponseModel(message, ErrorType: errorType)),
            ResultErrorType.ExternalService => StatusCode(502, new ErrorResponseModel(message, ErrorType: errorType)),
            _ => BadRequest(new ErrorResponseModel(message, ErrorType: errorType))
        };
    }

    #endregion

    #region Unified ApiResponse Methods

    /// <summary>
    /// Converts a Result to unified ApiResponse format with appropriate HTTP status
    /// </summary>
    protected IActionResult ToApiResponse<T>(Result<T> result, string? successMessage = null)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<T>.Success(result.Value, successMessage));
        }

        return ToApiErrorResponse<T>(result.Error, result.ErrorType);
    }

    /// <summary>
    /// Converts a Result to unified ApiResponse format for created resources (HTTP 201)
    /// </summary>
    protected IActionResult ToApiCreatedResponse<T>(Result<T> result, string actionName, object? routeValues = null, string? successMessage = null)
    {
        if (!result.IsSuccess)
        {
            return ToApiErrorResponse<T>(result.Error, result.ErrorType);
        }

        return CreatedAtAction(actionName, routeValues, ApiResponse<T>.Success(result.Value, successMessage));
    }

    /// <summary>
    /// Returns a success ApiResponse without data
    /// </summary>
    protected IActionResult ApiOk(string? message = null)
    {
        return Ok(ApiResponse.Success(message));
    }

    /// <summary>
    /// Returns a success ApiResponse with data
    /// </summary>
    protected IActionResult ApiOk<T>(T data, string? message = null)
    {
        return Ok(ApiResponse<T>.Success(data, message));
    }

    /// <summary>
    /// Returns an error ApiResponse with appropriate HTTP status
    /// </summary>
    protected IActionResult ApiError(string message, ResultErrorType errorType = ResultErrorType.Validation, List<ApiError>? errors = null)
    {
        var response = ApiResponse.Error(message, errors ?? new List<ApiError>
        {
            new ApiError(null, errorType.ToString(), message)
        });

        return errorType switch
        {
            ResultErrorType.NotFound => NotFound(response),
            ResultErrorType.Forbidden => StatusCode(403, response),
            ResultErrorType.Unauthorized => Unauthorized(response),
            ResultErrorType.Conflict => Conflict(response),
            ResultErrorType.ExternalService => StatusCode(502, response),
            _ => BadRequest(response)
        };
    }

    /// <summary>
    /// Returns an error ApiResponse for validation errors
    /// </summary>
    protected IActionResult ApiValidationError(string message, List<ApiError> errors)
    {
        return BadRequest(ApiResponse.Error(message, errors));
    }

    private IActionResult ToApiErrorResponse<T>(string? error, ResultErrorType? errorType)
    {
        var message = error ?? "An error occurred";
        var errors = new List<ApiError>
        {
            new ApiError(null, errorType?.ToString(), message)
        };

        var response = ApiResponse<T>.Error(message, errors);

        return errorType switch
        {
            ResultErrorType.NotFound => NotFound(response),
            ResultErrorType.Forbidden => StatusCode(403, response),
            ResultErrorType.Unauthorized => Unauthorized(response),
            ResultErrorType.Conflict => Conflict(response),
            ResultErrorType.ExternalService => StatusCode(502, response),
            _ => BadRequest(response)
        };
    }

    #endregion
}
