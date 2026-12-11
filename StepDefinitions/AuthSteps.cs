using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class AuthSteps(ScenarioContext context)
{
    private ApiResponse? _response;
    private string? _token;

    [Given("I have valid DummyJSON credentials")]
    public void GivenValidCredentials() { }

    [When("I submit the login request")]
    public async Task WhenSubmitLogin()
    {
        using var client = new ApiClient();
        _response = await new AuthService(client).LoginAsync(Settings.Username, Settings.Password);
        context[ScenarioKeys.Response] = _response;
        context[ScenarioKeys.StatusCode] = (int)_response.StatusCode;

        _token = _response.Body?["accessToken"]?.GetValue<string>();
        if (!string.IsNullOrWhiteSpace(_token))
            context[ScenarioKeys.AccessToken] = _token;
    }

    [Then("the API response status should be {int}")]
    public void ThenStatusShouldBe(int expectedStatus)
    {
        Assert.That(context[ScenarioKeys.StatusCode], Is.EqualTo(expectedStatus));
    }

    [Then("an access token should be returned")]
    public void ThenAccessTokenReturned()
    {
        Assert.That(_token, Is.Not.Null.And.Not.Empty);
    }

    [Given("I have authenticated successfully")]
    public async Task GivenAuthenticated()
    {
        using var client = new ApiClient();
        var response = await new AuthService(client).LoginAsync(Settings.Username, Settings.Password);
        Assert.That((int)response.StatusCode, Is.EqualTo(200));
        var token = response.Body?["accessToken"]?.GetValue<string>();
        Assert.That(token, Is.Not.Null.And.Not.Empty);
        context[ScenarioKeys.AccessToken] = token!;
    }

    [When("I request the current authenticated user")]
    public async Task WhenRequestCurrentUser()
    {
        using var client = new ApiClient((string)context[ScenarioKeys.AccessToken]);
        _response = await new AuthService(client).GetCurrentUserAsync();
        context[ScenarioKeys.Response] = _response;
        context[ScenarioKeys.StatusCode] = (int)_response.StatusCode;
    }

    [Then("the authenticated user's ID, first name and last name should be correct")]
    public void ThenAuthenticatedUserDetailsCorrect()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(), Is.EqualTo(1));
            Assert.That(body["firstName"]!.GetValue<string>(), Is.EqualTo("Emily"));
            Assert.That(body["lastName"]!.GetValue<string>(), Is.EqualTo("Johnson"));
        });
    }
}
