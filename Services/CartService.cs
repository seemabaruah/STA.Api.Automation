namespace STA.Api.Automation.Services;

public sealed class CartService(ApiClient apiClient)
{
    public Task<ApiResponse> AddCartAsync(int userId, int[] productIds) =>
        apiClient.PostAsync("carts/add", new
        {
            userId,
            products = productIds.Select(id => new { id, quantity = 1 }).ToArray()
        });

    public Task<ApiResponse> DeleteCartAsync(int cartId) =>
        apiClient.DeleteAsync($"carts/{cartId}");
}
