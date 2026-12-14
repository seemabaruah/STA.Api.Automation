using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Models;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class CartSteps(ScenarioContext context)
{
    [When("I create a cart containing five products")]
    public async Task WhenCreateCart()
    {
        var productIds = Settings.CartProductIds;

        Assert.That(productIds.Length, Is.EqualTo(5),
            "Exactly five product IDs must be configured.");

        var request = new CartCreateRequest
        {
            UserId = Settings.CartUserId,
            Products = productIds.Select(id => new CartProductRequest
            {
                Id = id,
                Quantity = 1
            }).ToList()
        };

        using var client = new ApiClient();

        var response = await new CartService(client).AddCartAsync(request);

        context[ScenarioKeys.Response] = response;
        context[ScenarioKeys.StatusCode] = (int)response.StatusCode;
    }

    [Then("the cart should contain five products")]
    public void ThenCartContainsFiveProducts()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;

        var products = body["products"]!.AsArray();

        var returnedIds = products
            .Select(product => product!["id"]!.GetValue<int>())
            .ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(products.Count, Is.EqualTo(5));
            Assert.That(body["totalProducts"]!.GetValue<int>(), Is.EqualTo(5));
            Assert.That(returnedIds, Is.EqualTo(Settings.CartProductIds));
        });
    }

    [Then("the overall discount percentage should be correctly calculated")]
    public void ThenOverallDiscountCorrect()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;
        var products = body["products"]!.AsArray();

        decimal expectedTotal = 0m;
        decimal expectedDiscountedTotal = 0m;

        foreach (var product in products)
        {
            var price = product!["price"]!.GetValue<decimal>();
            var quantity = product["quantity"]!.GetValue<int>();
            var discountPercentage =
                product["discountPercentage"]!.GetValue<decimal>();

            // Calculate the expected discounted unit price.
            var expectedDiscountedPrice = Math.Round(
            price * quantity * (1m - discountPercentage / 100m),
            0,
            MidpointRounding.AwayFromZero);

            var actualDiscountedPrice =
                product["discountedPrice"]!.GetValue<decimal>();

            Assert.That(
                actualDiscountedPrice,
                Is.EqualTo(expectedDiscountedPrice).Within(0.01m),
                $"Incorrect discounted price for product ID {product["id"]}");

            expectedTotal += price * quantity;
            expectedDiscountedTotal += expectedDiscountedPrice;
        }

        var actualTotal = body["total"]!.GetValue<decimal>();
        var actualDiscountedTotal =
            body["discountedTotal"]!.GetValue<decimal>();

        Assert.Multiple(() =>
        {
            Assert.That(actualTotal,
                Is.EqualTo(expectedTotal).Within(0.01m));

            Assert.That(actualDiscountedTotal,
                Is.EqualTo(expectedDiscountedTotal).Within(0.05m));
        });

        var overallDiscountPercentage =
            (actualTotal - actualDiscountedTotal) / actualTotal * 100m;

            const decimal expectedOverallDiscountPercentage = 13.37m;

            Assert.That(
                overallDiscountPercentage,
                Is.EqualTo(expectedOverallDiscountPercentage).Within(0.01m),
                "The overall cart discount percentage was incorrect.");

        TestContext.Progress.WriteLine(
            $"Expected cart total: {expectedTotal:F2}");

        TestContext.Progress.WriteLine(
            $"Expected discounted total: {expectedDiscountedTotal:F2}");

        TestContext.Progress.WriteLine(
            $"Overall cart discount: {overallDiscountPercentage:F2}%");
    }

    [When("I delete the configured cart")]
    public async Task WhenDeleteCart()
    {
        using var client = new ApiClient();

        var response = await new CartService(client)
            .DeleteCartAsync(Settings.CartToDeleteId);

        context[ScenarioKeys.Response] = response;
        context[ScenarioKeys.StatusCode] = (int)response.StatusCode;
    }

    [Then("the cart response should confirm deletion")]
    public void ThenCartDeleted()
    {
        var body = ((ApiResponse)context[ScenarioKeys.Response]).Body!;

        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(),
                Is.EqualTo(Settings.CartToDeleteId));

            Assert.That(body["isDeleted"]!.GetValue<bool>(),
                Is.True);

            Assert.That(body["deletedOn"], Is.Not.Null);
        });
    }
}