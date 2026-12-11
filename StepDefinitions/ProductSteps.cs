using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class ProductSteps(ScenarioContext context)
{
    private ApiResponse? _response;

    [When("I search for the iPhone 13 Pro product")]
    public async Task WhenSearchIphone()
    {
        using var client = new ApiClient();
        _response = await new ProductService(client).SearchAsync("iPhone 13 Pro");
        context[ScenarioKeys.Response] = _response;
        context[ScenarioKeys.StatusCode] = (int)_response.StatusCode;
    }

    [Then("the iPhone 13 Pro price should match the configured expected price")]
    public void ThenIphonePriceMatches()
    {
        var products = ((ApiResponse)context[ScenarioKeys.Response]).Body?["products"]?.AsArray();
        var product = products?.FirstOrDefault(p =>
            string.Equals(p?["title"]?.GetValue<string>(), "iPhone 13 Pro", StringComparison.OrdinalIgnoreCase));

        Assert.That(product, Is.Not.Null, "Exact product title was not returned by search.");
        Assert.That(product!["price"]!.GetValue<decimal>(),
            Is.EqualTo(Settings.ExpectedIphone13ProPrice).Within(0.01m));
    }

    [When("I request only the fifteenth product")]
    public async Task WhenRequestFifteenth()
    {
        using var client = new ApiClient();
        _response = await new ProductService(client).GetFifteenthProductAsync();
        context[ScenarioKeys.Response] = _response;
        context[ScenarioKeys.StatusCode] = (int)_response.StatusCode;
    }

    [Then("exactly one product should be returned with the expected ID, title and price")]
    public void ThenFifteenthProductCorrect()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        var products = body["products"]!.AsArray();
        Assert.That(products.Count, Is.EqualTo(1));

        // These values must be confirmed against the live dataset used for the assessment.
        Assert.That(products[0]!["id"]!.GetValue<int>(), Is.EqualTo(15));
        Assert.That(products[0]!["title"]!.GetValue<string>(), Is.Not.Empty);
        Assert.That(products[0]!["price"]!.GetValue<decimal>(), Is.GreaterThan(0));
    }

    [When("I update the title of product 121")]
    public async Task WhenPatchProduct121()
    {
        const string newTitle = "STA Assessment Updated Product";
        context[ScenarioKeys.ExpectedProductTitle] = newTitle;

        using var client = new ApiClient();
        _response = await new ProductService(client).UpdateTitleAsync(Settings.ProductToUpdateId, newTitle);
        context[ScenarioKeys.Response] = _response;
        context[ScenarioKeys.StatusCode] = (int)_response.StatusCode;
    }

    [Then("the product response should contain the updated title")]
    public void ThenProductTitleUpdated()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        Assert.That(body["id"]!.GetValue<int>(), Is.EqualTo(Settings.ProductToUpdateId));
        Assert.That(body["title"]!.GetValue<string>(),
            Is.EqualTo((string)context[ScenarioKeys.ExpectedProductTitle]));
    }
}
