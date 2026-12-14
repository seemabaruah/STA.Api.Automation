using STA.Api.Automation.Models;

namespace STA.Api.Automation.Services;

public sealed class CartService(ApiClient apiClient)
{
    // Sends a POST request to create a cart with the supplied user and product details.
    public Task<ApiResponse> AddCartAsync(CartCreateRequest request) =>
        apiClient.PostAsync("carts/add", request);

    // Sends a DELETE request for the specified cart ID.
    public Task<ApiResponse> DeleteCartAsync(int cartId) =>
        apiClient.DeleteAsync($"carts/{cartId}");
}
