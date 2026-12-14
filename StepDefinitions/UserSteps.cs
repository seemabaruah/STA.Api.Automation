
using System.Text.Json.Nodes;
using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Models;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class UserSteps(ScenarioContext context)
{
    private UserCreateRequest? _submittedUser;

    [When("I request users with red hair")]
    public async Task WhenRequestRedHairUsers()
    {
        using var client = new ApiClient();

        UserService userService = new(client);

        ApiResponse response = await userService.GetRedHairUsersAsync();

        StoreResponse(response);
    }

    [Then("every returned user should have red hair")]
    public void ThenEveryUserHasRedHair()
    {
        JsonNode body = GetResponseBody();

        JsonArray? users = body["users"]?.AsArray();

        Assert.That(users, Is.Not.Null,
            "The response should contain a users array.");

        Assert.That(users!.Count, Is.GreaterThan(0),
            "At least one user should match the red hair filter.");

        bool allUsersHaveRedHair = users.All(user =>
            string.Equals(
                user?["hair"]?["color"]?.GetValue<string>(),
                "Red",
                StringComparison.OrdinalIgnoreCase));

        Assert.That(allUsersHaveRedHair, Is.True,
            "Every returned user should have red hair.");
    }

    [Then("exactly {int} users should be returned")]
    public void ThenExpectedNumberOfUsersReturned(int expectedCount)
    {
        JsonNode body = GetResponseBody();

        JsonArray? users = body["users"]?.AsArray();

        Assert.That(users, Is.Not.Null,
            "The response should contain a users array.");

        Assert.That(
            users!.Count,
            Is.EqualTo(expectedCount),
            $"Expected exactly {expectedCount} users with red hair.");
    }

    [When("I add a user with the following details")]
    public async Task WhenAddUserWithDetails(DataTable userDetails)
    {
        var values = userDetails.Rows.ToDictionary(
            row => row["Field"],
            row => row["ExpectedValue"]);

        _submittedUser = new UserCreateRequest
        {
            FirstName = values["firstName"],
            LastName = values["lastName"],
            Age = int.Parse(values["age"]),
            Gender = values["gender"],

            Hair = new HairDetails
            {
                Color = values["hairColor"],
                Type = values["hairType"]
            },

            Address = new AddressDetails
            {
                Address = "17 Example Street",
                City = values["city"],
                State = "Greater London",
                StateCode = "GL",
                PostalCode = "SW1A 1AA",

                Coordinates = new CoordinatesDetails
                {
                    Lat = 51.5072,
                    Lng = -0.1276
                },

                Country = values["country"]
            }
        };

        using var client = new ApiClient();

        UserService userService = new(client);

        ApiResponse response = await userService.AddUserAsync(_submittedUser);

        StoreResponse(response);
    }

    [Then("the created user response should contain the submitted details")]
    public void ThenCreatedUserContainsDetails()
    {
        Assert.That(_submittedUser, Is.Not.Null,
            "The submitted user data should have been created.");

        JsonNode body = GetResponseBody();

        Assert.Multiple(() =>
        {
            Assert.That(body["id"], Is.Not.Null,
                "The response should contain a user ID.");

            Assert.That(body["firstName"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser!.FirstName));

            Assert.That(body["lastName"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.LastName));

            Assert.That(body["age"]?.GetValue<int>(),
                Is.EqualTo(_submittedUser.Age));

            Assert.That(body["gender"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Gender));

            Assert.That(body["hair"]?["color"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Hair.Color));

            Assert.That(body["hair"]?["type"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Hair.Type));

            Assert.That(body["address"]?["address"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Address.Address));

            Assert.That(body["address"]?["city"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Address.City));

            Assert.That(body["address"]?["state"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Address.State));

            Assert.That(body["address"]?["stateCode"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Address.StateCode));

            Assert.That(body["address"]?["postalCode"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Address.PostalCode));

            Assert.That(body["address"]?["coordinates"]?["lat"]?.GetValue<double>(),
                Is.EqualTo(_submittedUser.Address.Coordinates.Lat));

            Assert.That(body["address"]?["coordinates"]?["lng"]?.GetValue<double>(),
                Is.EqualTo(_submittedUser.Address.Coordinates.Lng));

            Assert.That(body["address"]?["country"]?.GetValue<string>(),
                Is.EqualTo(_submittedUser.Address.Country));
        });
    }

    private void StoreResponse(ApiResponse response)
    {
        context[ScenarioKeys.Response] = response;
        context[ScenarioKeys.StatusCode] = (int)response.StatusCode;
    }

    private JsonNode GetResponseBody()
    {
        ApiResponse response = context.Get<ApiResponse>(ScenarioKeys.Response);

        Assert.That(response.Body, Is.Not.Null,
            "The API response body should not be null.");

        return response.Body!;
    }
}
