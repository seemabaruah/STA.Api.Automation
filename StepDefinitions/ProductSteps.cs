using System.Text.Json.Nodes;
using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Models;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class ProductSteps(ScenarioContext context)
{
    private const string UpdatedProductTitle =
        "STA Assessment Updated Product";

    [When("I search for the iPhone 13 Pro product")]
    public async Task WhenSearchIphone()
    {
        using var client = new ApiClient();

        var response = await new ProductService(client)
            .SearchAsync("iPhone 13 Pro");

        StoreResponse(response);
    }

    [Then("the iPhone 13 Pro price should match the configured expected price")]
    public void ThenIphonePriceMatches()
    {
        JsonNode body = GetResponseBody();

        JsonArray? products = body["products"]?.AsArray();

        Assert.That(products, Is.Not.Null,
            "The response should contain a products array.");

        JsonNode? product = products!.FirstOrDefault(p =>
            string.Equals(
                p?["title"]?.GetValue<string>(),
                "iPhone 13 Pro",
                StringComparison.OrdinalIgnoreCase));

        Assert.That(product, Is.Not.Null,
            "The exact iPhone 13 Pro product was not returned.");

        decimal actualPrice = product!["price"]!.GetValue<decimal>();

        Assert.That(actualPrice,
            Is.EqualTo(Settings.ExpectedIphone13ProPrice).Within(0.01m),
            "The iPhone 13 Pro price does not match the configured expected price.");
    }

    [When("I request only the fifteenth product")]
    public async Task WhenRequestFifteenth()
    {
        using var client = new ApiClient();

        var response = await new ProductService(client)
            .GetFifteenthProductAsync();

        StoreResponse(response);
    }

    [Then("exactly one product should be returned with the expected ID, title and price")]
    public void ThenFifteenthProductCorrect()
    {
        JsonNode body = GetResponseBody();

        JsonArray? products = body["products"]?.AsArray();

        Assert.That(products, Is.Not.Null,
            "The response should contain a products array.");

        Assert.That(products!.Count, Is.EqualTo(1),
            "Exactly one product should be returned.");

        // Expected values will be configured after verifying the API dataset.
        JsonNode product = products[0]!;

        Assert.Multiple(() =>
        {
            Assert.That(product["id"]!.GetValue<int>(),
                Is.EqualTo(Settings.FifteenthProductId));

            Assert.That(product["title"]!.GetValue<string>(),
                Is.EqualTo(Settings.FifteenthProductTitle));

            Assert.That(product["price"]!.GetValue<decimal>(),
                Is.EqualTo(Settings.FifteenthProductPrice).Within(0.01m));
        });
    }

    [When("I update the title of product 121")]
    public async Task WhenPatchProduct121()
    {
        var request = new ProductUpdateRequest
        {
            Title = UpdatedProductTitle
        };

        context[ScenarioKeys.ExpectedProductTitle] = request.Title;

        using var client = new ApiClient();

        var response = await new ProductService(client)
            .UpdateTitleAsync(Settings.ProductToUpdateId, request);

        StoreResponse(response);
    }

    [Then("the product response should contain the updated title")]
    public void ThenProductTitleUpdated()
    {
        JsonNode body = GetResponseBody();

        string expectedTitle =
            (string)context[ScenarioKeys.ExpectedProductTitle];

        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(),
                Is.EqualTo(Settings.ProductToUpdateId));

            Assert.That(body["title"]!.GetValue<string>(),
                Is.EqualTo(expectedTitle));
        });
    }

    private void StoreResponse(ApiResponse response)
    {
        context[ScenarioKeys.Response] = response;
        context[ScenarioKeys.StatusCode] = (int)response.StatusCode;
    }

    private JsonNode GetResponseBody()
    {
        ApiResponse response =
            (ApiResponse)context[ScenarioKeys.Response];

        Assert.That(response.Body, Is.Not.Null,
            "The API response body should not be null.");

        return response.Body!;
    }
}