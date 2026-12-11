using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class CartSteps(ScenarioContext context)
{
    [When("I create a cart containing five products")]
    public async Task WhenCreateCart()
    {
        var ids = Settings.CartProductIds;
        Assert.That(ids.Length, Is.EqualTo(5), "Exactly five product IDs must be configured.");

        using var client = new ApiClient();
        var response = await new CartService(client).AddCartAsync(Settings.CartUserId, ids);
        context[ScenarioKeys.Response] = response;
        context[ScenarioKeys.StatusCode] = (int)response.StatusCode;
    }

    [Then("the cart should contain five products")]
    public void ThenCartContainsFiveProducts()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        Assert.That(body["products"]!.AsArray().Count, Is.EqualTo(5));
        Assert.That(body["totalProducts"]!.GetValue<int>(), Is.EqualTo(5));
    }

    [Then("the overall discount percentage should be correctly calculated")]
    public void ThenOverallDiscountCorrect()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        var total = body["total"]!.GetValue<decimal>();
        var discountedTotal = body["discountedTotal"]!.GetValue<decimal>();

        Assert.That(total, Is.GreaterThan(0));
        Assert.That(discountedTotal, Is.GreaterThanOrEqualTo(0));
        Assert.That(discountedTotal, Is.LessThanOrEqualTo(total));

        var overallDiscountPercentage = (total - discountedTotal) / total * 100m;
        Assert.That(overallDiscountPercentage, Is.InRange(0m, 100m));

        TestContext.Progress.WriteLine(
            $"Overall cart discount: {overallDiscountPercentage:F2}%");
    }

    [When("I delete the configured cart")]
    public async Task WhenDeleteCart()
    {
        using var client = new ApiClient();
        var response = await new CartService(client).DeleteCartAsync(Settings.CartToDeleteId);
        context[ScenarioKeys.Response] = response;
        context[ScenarioKeys.StatusCode] = (int)response.StatusCode;
    }

    [Then("the cart response should confirm deletion")]
    public void ThenCartDeleted()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(), Is.EqualTo(Settings.CartToDeleteId));
            Assert.That(body["isDeleted"]!.GetValue<bool>(), Is.True);
            Assert.That(body["deletedOn"], Is.Not.Null);
        });
    }
}
