
using NUnit.Framework;
using Reqnroll;
using STA.Api.Automation.Models;
using STA.Api.Automation.Services;
using STA.Api.Automation.Support;

namespace STA.Api.Automation.StepDefinitions;

[Binding]
public sealed class CartSteps(ScenarioContext context)
{
    private CartCreateRequest? _submittedCart;

    [When("I create a cart containing five products")]
    public async Task WhenCreateCart()
    {
        var productIds = Settings.CartProductIds;

        Assert.That(productIds.Length, Is.EqualTo(5),
            "Exactly five product IDs must be configured.");

        _submittedCart = new CartCreateRequest
        {
            UserId = Settings.CartUserId,
            Products = productIds.Select(id => new CartProductRequest
            {
                Id = id,
                Quantity = 1
            }).ToList()
        };

        using var client = new ApiClient();

        var response = await new CartService(client)
            .AddCartAsync(_submittedCart);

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

        var expectedTotalQuantity = _submittedCart!.Products
            .Sum(product => product.Quantity);

        Assert.Multiple(() =>
        {
            Assert.That(products.Count, Is.EqualTo(5),
                "The cart should contain exactly five products.");

            Assert.That(body["totalProducts"]!.GetValue<int>(),
                Is.EqualTo(_submittedCart.Products.Count));

            Assert.That(returnedIds, Is.EqualTo(Settings.CartProductIds),
                "The returned product IDs should match the submitted product IDs.");

            Assert.That(body["userId"]!.GetValue<int>(),
                Is.EqualTo(_submittedCart.UserId),
                "The cart should belong to the configured user.");

            Assert.That(body["totalQuantity"]!.GetValue<int>(),
                Is.EqualTo(expectedTotalQuantity),
                "The total quantity should match the submitted quantities.");
        });

        var expectedQuantities = _submittedCart.Products
            .ToDictionary(product => product.Id, product => product.Quantity);

        foreach (var product in products)
        {
            int productId = product!["id"]!.GetValue<int>();
            int actualQuantity = product["quantity"]!.GetValue<int>();

            Assert.That(
                actualQuantity,
                Is.EqualTo(expectedQuantities[productId]),
                $"Incorrect quantity returned for product ID {productId}.");
        }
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
            decimal price = product!["price"]!.GetValue<decimal>();

            int quantity = product["quantity"]!.GetValue<int>();

            decimal discountPercentage =
                product["discountPercentage"]!.GetValue<decimal>();

            // Calculate the original line total before applying the discount.
            decimal expectedLineTotal = price * quantity;

            // Apply the discount to the line total and round to the nearest whole number.
            decimal expectedDiscountedLineTotal = Math.Round(
                expectedLineTotal * (1m - discountPercentage / 100m),
                0,
                MidpointRounding.AwayFromZero);

            decimal actualDiscountedPrice =
                product["discountedPrice"]!.GetValue<decimal>();

            Assert.That(
                actualDiscountedPrice,
                Is.EqualTo(expectedDiscountedLineTotal).Within(0.01m),
                $"Incorrect discounted line total for product ID {product["id"]}.");

            expectedTotal += expectedLineTotal;
            expectedDiscountedTotal += expectedDiscountedLineTotal;
        }

        decimal actualTotal = body["total"]!.GetValue<decimal>();

        decimal actualDiscountedTotal =
            body["discountedTotal"]!.GetValue<decimal>();

        Assert.Multiple(() =>
        {
            Assert.That(actualTotal,
                Is.EqualTo(expectedTotal).Within(0.01m),
                "The original cart total was incorrect.");

            Assert.That(actualDiscountedTotal,
                Is.EqualTo(expectedDiscountedTotal).Within(0.05m),
                "The discounted cart total was incorrect.");
        });

        decimal overallDiscountPercentage =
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
