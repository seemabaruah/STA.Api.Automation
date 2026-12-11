using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class UserSteps(ScenarioContext context)
{
    private ApiResponse? _response;
    private object? _submittedUser;

    [When("I request users with red hair")]
    public async Task WhenRequestRedHairUsers()
    {
        using var client = new ApiClient();
        _response = await new UserService(client).GetRedHairUsersAsync();
        context[ScenarioKeys.Response] = _response;
        context[ScenarioKeys.StatusCode] = (int)_response.StatusCode;
    }

    [Then("every returned user should have red hair")]
    public void ThenEveryUserHasRedHair()
    {
        var users = ((ApiResponse)context[ScenarioKeys.Response]).Body?["users"]?.AsArray();
        Assert.That(users, Is.Not.Null);
        Assert.That(users!.Count, Is.GreaterThan(0));
        Assert.That(users.All(u => string.Equals(
            u?["hair"]?["color"]?.GetValue<string>(), "Red", StringComparison.Ordinal)), Is.True);
    }

    [Then("the response should contain the matching user count")]
    public void ThenMatchingUserCount()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        Assert.That(body["total"]!.GetValue<int>(), Is.EqualTo(body["users"]!.AsArray().Count));
    }

    [When("I add a user with complete personal and address details")]
    public async Task WhenAddCompleteUser()
    {
        _submittedUser = new
        {
            firstName = "Taylor",
            lastName = "Morgan",
            age = 29,
            gender = "female",
            hair = new { color = "Red", type = "Curly" },
            address = new
            {
                address = "17 Example Street",
                city = "London",
                state = "Greater London",
                stateCode = "LND",
                postalCode = "SW1A 1AA",
                country = "United Kingdom"
            }
        };

        using var client = new ApiClient();
        _response = await new UserService(client).AddUserAsync(_submittedUser);
        context[ScenarioKeys.Response] = _response;
        context[ScenarioKeys.StatusCode] = (int)_response.StatusCode;
    }

    [Then("the created user response should contain the submitted details")]
    public void ThenCreatedUserContainsDetails()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        Assert.Multiple(() =>
        {
            Assert.That(body["id"], Is.Not.Null);
            Assert.That(body["firstName"]!.GetValue<string>(), Is.EqualTo("Taylor"));
            Assert.That(body["lastName"]!.GetValue<string>(), Is.EqualTo("Morgan"));
            Assert.That(body["age"]!.GetValue<int>(), Is.EqualTo(29));
            Assert.That(body["gender"]!.GetValue<string>(), Is.EqualTo("female"));
            Assert.That(body["hair"]?["color"]!.GetValue<string>(), Is.EqualTo("Red"));
            Assert.That(body["hair"]?["type"]!.GetValue<string>(), Is.EqualTo("Curly"));
            Assert.That(body["address"]?["city"]!.GetValue<string>(), Is.EqualTo("London"));
            Assert.That(body["address"]?["country"]!.GetValue<string>(), Is.EqualTo("United Kingdom"));
        });
    }
}
