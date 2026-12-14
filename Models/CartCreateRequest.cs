using System.Text.Json.Serialization;

namespace STA.Api.Automation.Models;

public sealed class CartCreateRequest
{
    [JsonPropertyName("userId")]
    public int UserId { get; init; }

    [JsonPropertyName("products")]
    public List<CartProductRequest> Products { get; init; } = [];
}

public sealed class CartProductRequest
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }
}