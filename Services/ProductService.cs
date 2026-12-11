namespace STA.Api.Automation.Services;

public sealed class ProductService(ApiClient apiClient)
{
    public Task<ApiResponse> SearchAsync(string query) =>
        apiClient.GetAsync($"products/search?q={Uri.EscapeDataString(query)}");

    // skip=14 returns the 15th item when using one-based ordinal numbering.
    public Task<ApiResponse> GetFifteenthProductAsync() =>
        apiClient.GetAsync("products?limit=1&skip=14");

    public Task<ApiResponse> UpdateTitleAsync(int productId, string title) =>
        apiClient.PatchAsync($"products/{productId}", new { title });
}
