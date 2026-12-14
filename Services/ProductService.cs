using STA.Api.Automation.Models;

namespace STA.Api.Automation.Services;

public sealed class ProductService(ApiClient apiClient)
{
    // Searches products using the supplied search term.
    public Task<ApiResponse> SearchAsync(string query) =>
        apiClient.GetAsync(
            $"products/search?q={Uri.EscapeDataString(query)}");

    // Skip the first 14 products and return one item (the 15th product).
    public Task<ApiResponse> GetFifteenthProductAsync() =>
        apiClient.GetAsync("products?limit=1&skip=14");

    // Updates the title of an existing product using a PATCH request.
    public Task<ApiResponse> UpdateTitleAsync(
        int productId,
        ProductUpdateRequest request) =>
        apiClient.PatchAsync($"products/{productId}", request);
}
