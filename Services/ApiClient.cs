
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace STA.Api.Automation.Services;

public sealed class ApiClient : IDisposable
{
    private readonly HttpClient _httpClient;

    public ApiClient(string? accessToken = null)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(Support.Settings.BaseUrl)
        };

        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
        }
    }

    public Task<ApiResponse> GetAsync(string path) =>
        SendAsync(HttpMethod.Get, path);

    public Task<ApiResponse> PostAsync(string path, object payload) =>
        SendAsync(HttpMethod.Post, path, payload);

    public Task<ApiResponse> PatchAsync(string path, object payload) =>
        SendAsync(HttpMethod.Patch, path, payload);

    public Task<ApiResponse> DeleteAsync(string path) =>
        SendAsync(HttpMethod.Delete, path);

    private async Task<ApiResponse> SendAsync(
        HttpMethod method,
        string path,
        object? payload = null)
    {
        using var request = new HttpRequestMessage(method, path);

        if (payload is not null)
        {
            var json = JsonSerializer.Serialize(payload);

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");
        }

        HttpResponseMessage response;

        try
        {
            response = await _httpClient.SendAsync(request);
        }
        catch (HttpRequestException ex)
        {
            throw new HttpRequestException(
                $"HTTP request failed. Method: {method}, Endpoint: {path}. " +
                $"Details: {ex.Message}",
                ex);
        }

        using (response)
        {
            var content = await response.Content.ReadAsStringAsync();

            JsonNode? body;

            try
            {
                body = string.IsNullOrWhiteSpace(content)
                    ? null
                    : JsonNode.Parse(content);
            }
            catch (JsonException ex)
            {
                var contentType = response.Content.Headers.ContentType?.MediaType
                    ?? "Unknown";

                throw new InvalidOperationException(
                    $"Invalid JSON response. Method: {method}, " +
                    $"Endpoint: {path}, " +
                    $"HTTP status: {(int)response.StatusCode} " +
                    $"({response.StatusCode}), " +
                    $"Content-Type: {contentType}.",
                    ex);
            }

            return new ApiResponse(response.StatusCode, body);
        }
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
