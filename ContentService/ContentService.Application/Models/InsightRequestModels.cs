using System.Text.Json;
using System.Text.Json.Serialization;

namespace ContentService.Application.Models;

/// <summary>
/// Accepts both JSON strings ("19", "my-slug") and JSON numbers (19) for InsightId.
/// datum_child_api clients send the HashId as a number; URL slug clients send a string.
/// </summary>
internal class StringOrNumberConverter : JsonConverter<string?>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => reader.GetInt64().ToString(),
            JsonTokenType.Null   => null,
            _ => throw new JsonException($"Cannot convert {reader.TokenType} to string")
        };

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else writer.WriteStringValue(value);
    }
}

/// <summary>
/// Request model for insight listing.
/// </summary>
public class InsightListingRequestModel
{
    public string? Category { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}

/// <summary>
/// Request model for getting a single insight page.
/// </summary>
public class InsightPageRequestModel
{
    /// <summary>
    /// Accepts a numeric HashId (e.g. 19) or a URL slug (e.g. "my-insight-title").
    /// Both number and string JSON values are accepted.
    /// </summary>
    [JsonConverter(typeof(StringOrNumberConverter))]
    public string? InsightId { get; set; }
    public bool IsInsightView { get; set; }
    public string? Device { get; set; }
    public string? IP { get; set; }
}

/// <summary>
/// Request model for tracking insight document downloads.
/// </summary>
public class InsightDocumentTrackingRequestModel
{
    public int InsightId { get; set; }
}

/// <summary>
/// Request model for related insights.
/// </summary>
public class RelatedInsightsRequestModel
{
    public string? Category { get; set; }
    public int InsightId { get; set; }
    public bool RelatedInsights { get; set; } = true;
}

/// <summary>
/// Request model for non-hosted insight redirect.
/// </summary>
public class NonHostedInsightRequestModel
{
    [JsonConverter(typeof(StringOrNumberConverter))]
    public string? HashId { get; set; }
    public string? IP { get; set; }
}

/// <summary>
/// Request model for checking insight page access.
/// </summary>
public class InsightPageAccessRequestModel
{
    public bool IsRequest { get; set; }
}

/// <summary>
/// Request model for insights page view tracking.
/// </summary>
public class InsightsPageViewRequestModel
{
    public int InsightId { get; set; }
    public int? UserId { get; set; }
    public string? IP { get; set; }
    public string? Device { get; set; }
    public int ConfigurationsId { get; set; }
    public int? HostedConfigurationId { get; set; }
    public bool Nonhost { get; set; }
}

/// <summary>
/// Request model for checking insight page token.
/// </summary>
public class CheckInsightPageRequestModel
{
    public string? Token { get; set; }
}

/// <summary>
/// Request model for preview insights.
/// </summary>
public class PreviewInsightRequestModel
{
    [JsonConverter(typeof(StringOrNumberConverter))]
    public string? HashId { get; set; }
}
