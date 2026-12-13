using STA.Api.Automation.Models;

namespace STA.Api.Automation.Services;

public sealed class UserService(ApiClient apiClient)
{
    public Task<ApiResponse> GetRedHairUsersAsync() =>
        apiClient.GetAsync("users/filter?key=hair.color&value=Red&limit=0");

    public Task<ApiResponse> AddUserAsync(UserCreateRequest user) =>
        apiClient.PostAsync("users/add", user);
}