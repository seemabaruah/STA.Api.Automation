
using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class AuthSteps(ScenarioContext context)
{
    private ApiResponse? _response;

    [Given("I have valid DummyJSON credentials")]
    public void GivenValidCredentials()
    {
        Assert.That(Settings.Username, Is.Not.Null.And.Not.Empty);
        Assert.That(Settings.Password, Is.Not.Null.And.Not.Empty);
    }

    [When("I submit the login request")]
    public async Task WhenSubmitLogin()
    {
        _response = await LoginAsync();

        StoreResponse(_response);

        string? token = ExtractAccessToken(_response);

        if (!string.IsNullOrWhiteSpace(token))
        {
            context[ScenarioKeys.AccessToken] = token;
        }
    }

    [Then("the API response status should be {int}")]
    public void ThenStatusShouldBe(int expectedStatus)
    {
        int actualStatus = context.Get<int>(ScenarioKeys.StatusCode);

        Assert.That(actualStatus, Is.EqualTo(expectedStatus));
    }

    [Then("an access token should be returned")]
    public void ThenAccessTokenReturned()
    {
        string? token = context.Get<string>(ScenarioKeys.AccessToken);

        Assert.That(token, Is.Not.Null.And.Not.Empty);
    }

    [Given("I have authenticated successfully")]
    public async Task GivenAuthenticated()
    {
        ApiResponse response = await LoginAsync();

        Assert.That((int)response.StatusCode, Is.EqualTo(200));

        string? token = ExtractAccessToken(response);

        Assert.That(token, Is.Not.Null.And.Not.Empty);

        context[ScenarioKeys.AccessToken] = token!;
    }

    [When("I request the current authenticated user")]
    public async Task WhenRequestCurrentUser()
    {
        string accessToken = context.Get<string>(ScenarioKeys.AccessToken);

        using ApiClient client = new ApiClient(accessToken);

        AuthService authService = new AuthService(client);

        _response = await authService.GetCurrentUserAsync();

        StoreResponse(_response);
    }

    [Then("the authenticated user should have the following details")]
    public void ThenAuthenticatedUserDetailsCorrect(DataTable expectedDetails)
    {
        ApiResponse response = context.Get<ApiResponse>(ScenarioKeys.Response);

        var expectedValues = expectedDetails.Rows.ToDictionary(
            row => row["Field"],
            row => row["ExpectedValue"]);

        Assert.Multiple(() =>
        {
            Assert.That(
                response.Body!["id"]!.GetValue<int>(),
                Is.EqualTo(int.Parse(expectedValues["id"])));

            Assert.That(
                response.Body["firstName"]!.GetValue<string>(),
                Is.EqualTo(expectedValues["firstName"]));

            Assert.That(
                response.Body["lastName"]!.GetValue<string>(),
                Is.EqualTo(expectedValues["lastName"]));
        });
    }

    private async Task<ApiResponse> LoginAsync()
    {
        using ApiClient client = new ApiClient();

        AuthService authService = new AuthService(client);

        return await authService.LoginAsync(Settings.Username, Settings.Password);
    }

    private void StoreResponse(ApiResponse response)
    {
        context[ScenarioKeys.Response] = response;
        context[ScenarioKeys.StatusCode] = (int)response.StatusCode;
    }

    private static string? ExtractAccessToken(ApiResponse response)
    {
        return response.Body?["accessToken"]?.GetValue<string>();
    }
}
