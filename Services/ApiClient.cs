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
        _httpClient = new HttpClient { BaseAddress = new Uri(Support.Settings.BaseUrl) };
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(accessToken))
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
    }

    public async Task<ApiResponse> GetAsync(string path) =>
        await SendAsync(HttpMethod.Get, path);

    public async Task<ApiResponse> PostAsync(string path, object payload) =>
        await SendAsync(HttpMethod.Post, path, payload);

    public async Task<ApiResponse> PatchAsync(string path, object payload) =>
        await SendAsync(HttpMethod.Patch, path, payload);

    public async Task<ApiResponse> DeleteAsync(string path) =>
        await SendAsync(HttpMethod.Delete, path);

    private async Task<ApiResponse> SendAsync(HttpMethod method, string path, object? payload = null)
    {
        using var request = new HttpRequestMessage(method, path);

        if (payload is not null)
        {
            var json = JsonSerializer.Serialize(payload);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await _httpClient.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();

        JsonNode? body = string.IsNullOrWhiteSpace(content) ? null : JsonNode.Parse(content);
        return new ApiResponse(response.StatusCode, body);
    }

    public void Dispose() => _httpClient.Dispose();
}
