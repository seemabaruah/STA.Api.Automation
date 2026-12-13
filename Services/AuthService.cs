namespace STA.Api.Automation.Services;

/// <summary>
/// Provides API operations related to authentication.
/// </summary>
public sealed class AuthService(ApiClient apiClient)
{
    /// <summary>
    /// Authenticates a user and returns the API response containing the token.
    /// </summary>
    public Task<ApiResponse> LoginAsync(string username, string password) =>
        apiClient.PostAsync("auth/login", new
        {
            username,
            password,
            expiresInMins = 30
        });

    /// <summary>
    /// Retrieves the details of the currently authenticated user.
    /// </summary>
    public Task<ApiResponse> GetCurrentUserAsync() =>
        apiClient.GetAsync("auth/me");
}