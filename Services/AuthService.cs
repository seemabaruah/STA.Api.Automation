namespace STA.Api.Automation.Services;

public sealed class AuthService(ApiClient apiClient)
{
    public Task<ApiResponse> LoginAsync(string username, string password) =>
        apiClient.PostAsync("auth/login", new
        {
            username,
            password,
            expiresInMins = 30
        });

    public Task<ApiResponse> GetCurrentUserAsync() =>
        apiClient.GetAsync("auth/me");
}
