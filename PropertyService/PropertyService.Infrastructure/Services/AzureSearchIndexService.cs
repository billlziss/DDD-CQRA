using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Services;
using System.Data;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

namespace PropertyService.Infrastructure.Services;

/// <summary>
/// Azure AI Search indexing service.
/// Uploads property and user data to Azure AI Search indexes.
/// </summary>
public class AzureSearchIndexService : IAzureSearchIndexService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AzureSearchIndexService> _logger;
    private readonly IUserInfoService _userInfoService;
    private readonly string _connectionString;
    private readonly string _searchEndpoint;
    private readonly string _apiKey;

    public AzureSearchIndexService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<AzureSearchIndexService> logger,
        IUserInfoService userInfoService)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _userInfoService = userInfoService;

        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is not configured");

        _searchEndpoint = configuration["AzureSearch:Endpoint"]
            ?? throw new InvalidOperationException("AzureSearch:Endpoint is not configured");

        _apiKey = configuration["AzureSearch:ApiKey"]
            ?? throw new InvalidOperationException("AzureSearch:ApiKey is not configured");
    }

    public async Task<IndexUploadResult> UploadPropertiesToIndexAsync(int configurationId, CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new IndexUploadResult();

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);

            using var command = new SqlCommand("dbo.AIsearchProperty", connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 300
            };
            command.Parameters.AddWithValue("@ConfigurationId", configurationId);

            using var reader = await command.ExecuteReaderAsync(ct);
            var records = new List<Dictionary<string, object?>>();

            while (await reader.ReadAsync(ct))
            {
                var record = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var name = reader.GetName(i);
                    var value = reader.IsDBNull(i) ? null : reader.GetValue(i);

                    // Handle JSON fields
                    if (value is string strValue && IsJsonField(name))
                    {
                        try
                        {
                            value = JsonSerializer.Deserialize<object>(strValue);
                        }
                        catch
                        {
                            // Keep as string if not valid JSON
                        }
                    }

                    record[name] = value;
                }
                records.Add(record);
            }

            _logger.LogInformation("Fetched {Count} properties for indexing", records.Count);

            var batches = records.Chunk(100).ToList();
            for (var batchIndex = 0; batchIndex < batches.Count; batchIndex++)
            {
                var batch = batches[batchIndex];
                var uploadResult = await UploadBatchToIndexAsync("property", batch, ct);
                if (uploadResult.Success)
                {
                    result.UploadedRecords += batch.Length;
                }
                else
                {
                    result.FailedRecords.Add(new IndexUploadFailure
                    {
                        Page = 1,
                        RecordIndex = batchIndex,
                        StatusCode = uploadResult.StatusCode,
                        Error = uploadResult.Error
                    });
                }

                // Short delay between batches to avoid throttling; skip after last batch
                if (batchIndex < batches.Count - 1)
                    await Task.Delay(300, ct);
            }

            result.Success = result.FailedRecords.Count == 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Property index upload failed");
            result.ErrorMessage = ex.Message;
        }

        stopwatch.Stop();
        result.SyncDurationSeconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 2);

        return result;
    }

    public async Task<IndexUploadResult> UploadUsersToIndexAsync(int configurationId, CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new IndexUploadResult();

        try
        {
            // Get modified user IDs from AuthService (UserWatermark is AuthService-owned change tracking)
            var userIds = (await _userInfoService.GetRecentlyModifiedUserIdsAsync(5, ct)).ToList();

            if (userIds.Count == 0)
            {
                _logger.LogInformation("No modified users found for indexing");
                result.Success = true;
                stopwatch.Stop();
                result.SyncDurationSeconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 2);
                return result;
            }

            _logger.LogInformation("Fetching {Count} modified users from AuthService for indexing", userIds.Count);

            // Fetch agent data from AuthService via HTTP
            var agents = await _userInfoService.GetAgentsByIdsAsync(userIds, ct);
            var agentList = agents.ToList();

            _logger.LogInformation("Fetched {Count} agents for indexing", agentList.Count);

            var agentRecords = agentList.Select(agent => new Dictionary<string, object?>
            {
                ["Id"] = agent.Id,
                ["FirstName"] = agent.FirstName,
                ["LastName"] = agent.LastName,
                ["Email"] = agent.Email,
                ["Title"] = agent.Title,
                ["ProfileImage"] = agent.ProfileImage,
                ["Username"] = agent.Username,
                ["Bio"] = agent.Bio,
                ["LinkedIn"] = agent.LinkedIn,
                ["UserTypeId"] = agent.UserTypeId,
                ["Status"] = agent.Status,
                ["ConfigurationId"] = agent.ConfigurationId,
                ["IsSuperAuthorizedAccount"] = agent.IsSuperAuthorizedAccount,
                ["IsWebsiteVisibility"] = agent.IsWebsiteVisibility,
                ["DisplayOrder"] = agent.DisplayOrder,
                ["Street"] = agent.Street,
                ["City"] = agent.City,
                ["State"] = agent.State,
                ["ZipCode"] = agent.ZipCode,
                ["Country"] = agent.Country,
                ["WorkPhone"] = agent.WorkPhone,
                ["MobilePhone"] = agent.MobilePhone
            }).ToList();

            var batches = agentRecords.Chunk(100).ToList();
            for (var batchIndex = 0; batchIndex < batches.Count; batchIndex++)
            {
                var batch = batches[batchIndex];
                var uploadResult = await UploadBatchToIndexAsync("user", batch, ct);
                if (uploadResult.Success)
                {
                    result.UploadedRecords += batch.Length;
                }
                else
                {
                    result.FailedRecords.Add(new IndexUploadFailure
                    {
                        Page = 1,
                        RecordIndex = batchIndex,
                        StatusCode = uploadResult.StatusCode,
                        Error = uploadResult.Error
                    });
                }

                // Short delay between batches to avoid throttling; skip after last batch
                if (batchIndex < batches.Count - 1)
                    await Task.Delay(300, ct);
            }

            result.Success = result.FailedRecords.Count == 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "User index upload failed");
            result.ErrorMessage = ex.Message;
        }

        stopwatch.Stop();
        result.SyncDurationSeconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 2);

        return result;
    }

    private async Task<(bool Success, int StatusCode, string? Error)> UploadBatchToIndexAsync(
        string indexName,
        IList<Dictionary<string, object?>> batch,
        CancellationToken ct)
    {
        try
        {
            var docsWithAction = batch.Select(record =>
            {
                var doc = new Dictionary<string, object?>(record)
                {
                    ["@search.action"] = "upload"
                };
                return doc;
            }).ToList();

            var request = new HttpRequestMessage(HttpMethod.Post,
                $"{_searchEndpoint}/indexes/{indexName}/docs/index?api-version=2023-10-01-preview");
            request.Headers.Add("api-key", _apiKey);
            request.Content = JsonContent.Create(new { value = docsWithAction });

            var response = await _httpClient.SendAsync(request, ct);
            if (response.IsSuccessStatusCode)
                return (true, (int)response.StatusCode, null);

            var error = await response.Content.ReadAsStringAsync(ct);
            return (false, (int)response.StatusCode, error);
        }
        catch (Exception ex)
        {
            return (false, 0, ex.Message);
        }
    }

    private async Task<(bool Success, int StatusCode, string? Error)> UploadToIndexAsync(
        string indexName,
        Dictionary<string, object?> record,
        CancellationToken ct)
    {
        try
        {
            var uploadBody = new
            {
                value = new[]
                {
                    new Dictionary<string, object?>(record)
                    {
                        ["@search.action"] = "upload"
                    }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post,
                $"{_searchEndpoint}/indexes/{indexName}/docs/index?api-version=2023-10-01-preview");

            request.Headers.Add("api-key", _apiKey);
            request.Content = JsonContent.Create(uploadBody);

            var response = await _httpClient.SendAsync(request, ct);

            if (response.IsSuccessStatusCode)
            {
                return (true, (int)response.StatusCode, null);
            }

            var error = await response.Content.ReadAsStringAsync(ct);
            return (false, (int)response.StatusCode, error);
        }
        catch (Exception ex)
        {
            return (false, 0, ex.Message);
        }
    }

    private static bool IsJsonField(string fieldName)
    {
        return fieldName is
            "property_agent" or
            "ConfidentialAgreement" or
            "omddrelationship" or
            "PropertyLeadNotes" or
            "SuiteDetails" or
            "property_assign_agent" or
            "PropertyLeadOffers" or
            "property_document";
    }

}
