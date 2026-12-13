using System.Text.Json.Serialization;

namespace STA.Api.Automation.Models;

public sealed class UserCreateRequest
{
    [JsonPropertyName("firstName")]
    public string FirstName { get; init; } = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName { get; init; } = string.Empty;

    [JsonPropertyName("age")]
    public int Age { get; init; }

    [JsonPropertyName("gender")]
    public string Gender { get; init; } = string.Empty;

    [JsonPropertyName("hair")]
    public HairDetails Hair { get; init; } = new();

    [JsonPropertyName("address")]
    public AddressDetails Address { get; init; } = new();
}

public sealed class HairDetails
{
    [JsonPropertyName("color")]
    public string Color { get; init; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;
}

public sealed class AddressDetails
{
    [JsonPropertyName("address")]
    public string Address { get; init; } = string.Empty;

    [JsonPropertyName("city")]
    public string City { get; init; } = string.Empty;

    [JsonPropertyName("state")]
    public string State { get; init; } = string.Empty;

    [JsonPropertyName("stateCode")]
    public string StateCode { get; init; } = string.Empty;

    [JsonPropertyName("postalCode")]
    public string PostalCode { get; init; } = string.Empty;

    [JsonPropertyName("coordinates")]
    public CoordinatesDetails Coordinates { get; init; } = new();

    [JsonPropertyName("country")]
    public string Country { get; init; } = string.Empty;
}

public sealed class CoordinatesDetails
{
    [JsonPropertyName("lat")]
    public double Lat { get; init; }

    [JsonPropertyName("lng")]
    public double Lng { get; init; }
}