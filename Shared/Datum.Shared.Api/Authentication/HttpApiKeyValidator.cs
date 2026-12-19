using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Datum.Shared.Api.Authentication;

/// <summary>
/// Validates API keys by calling ApiKeyService via HTTP.
/// Use this implementation when your microservice needs to validate API keys
/// through the centralized ApiKeyService.
/// </summary>
public class HttpApiKeyValidator : IApiKeyValidator
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpApiKeyValidator> _logger;
    private const string ApiKeyHeaderName = "X-API-Key";

    public HttpApiKeyValidator(HttpClient httpClient, ILogger<HttpApiKeyValidator> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ApiKeyValidationResult> ValidateAsync(string apiKey, CancellationToken cancellationToken = default)
    {
        try
        {
            // Create request with API key in header (matching ApiKeysController.Validate contract)
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/apikeys/validate");
            request.Headers.Add(ApiKeyHeaderName, apiKey);

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API key validation failed with status {StatusCode}", response.StatusCode);
                return ApiKeyValidationResult.Failed("Invalid or expired API key");
            }

            // Parse wrapped ApiResponse<ApiKeyValidationResponseModel>
            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<ApiKeyValidationResponseModel>>(
                cancellationToken: cancellationToken);

            if (apiResponse == null)
            {
                return ApiKeyValidationResult.Failed("Invalid response from ApiKeyService");
            }

            // Check if the API response indicates an error
            if (apiResponse.Status == "error" || apiResponse.Data == null)
            {
                var errorMessage = apiResponse.Message ??
                    apiResponse.Errors?.FirstOrDefault()?.Description ??
                    "Invalid API key";
                return ApiKeyValidationResult.Failed(errorMessage);
            }

            var validationData = apiResponse.Data;

            if (!validationData.IsValid)
            {
                return ApiKeyValidationResult.Failed(
                    validationData.ErrorMessage ?? "Invalid API key");
            }

            return ApiKeyValidationResult.Success(
                validationData.UserId,
                validationData.ApiKeyId.ToString(),
                validationData.Scopes);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to connect to ApiKeyService for API key validation");
            return ApiKeyValidationResult.Failed("Authentication service unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during API key validation");
            return ApiKeyValidationResult.Failed("An error occurred during authentication");
        }
    }

    /// <summary>
    /// Response model matching ApiKeyService.Application.Models.ApiKey.ApiKeyValidationResponseModel
    /// </summary>
    private class ApiKeyValidationResponseModel
    {
        public bool IsValid { get; set; }
        public int? UserId { get; set; }
        public int ApiKeyId { get; set; }
        public List<string> Scopes { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }
}
