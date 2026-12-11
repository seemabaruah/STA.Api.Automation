namespace STA.Api.Automation.Services;

public sealed class UserService(ApiClient apiClient)
{
    public Task<ApiResponse> GetRedHairUsersAsync() =>
        apiClient.GetAsync("users/filter?key=hair.color&value=Red&limit=0");

    public Task<ApiResponse> AddUserAsync(object user) =>
        apiClient.PostAsync("users/add", user);
}
