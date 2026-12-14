using System.Text.Json.Serialization;

namespace STA.Api.Automation.Models;

public sealed class ProductUpdateRequest
{
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;
}