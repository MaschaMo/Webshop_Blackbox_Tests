using Microsoft.Playwright;
using WebShopTests.BlackBox;
using WebShopTests.BlackBox.GPT5NoMCP.Helpers;
using WebShopTests.BlackBox.GPT5NoMCP.PageObjects;
using Xunit;

namespace WebShopTests.BlackBox.GPT5NoMCP.Tests;

public class ShoppingFlowTests : IClassFixture<PlaywrightFixture>
{
    private readonly PlaywrightFixture _fx;
    public ShoppingFlowTests(PlaywrightFixture fx) { _fx = fx; }

    [Fact]
    [Trait("Model", TestCategories.GPT5)]
    public async Task Typical_Ecommerce_Flow_AddToCart_And_Checkout()
    {
        var page = await _fx.NewPageAsync();
        var artifacts = new ArtifactHelper(page, nameof(Typical_Ecommerce_Flow_AddToCart_And_Checkout));
        await artifacts.StartTracingAsync();

        try
        {
            var home = new HomePageModel(page);
            await home.NavigateAsync();

            // Find and click Add to Cart buttons
            var addButtons = await home.GetAddToCartButtonsAsync();
            if (addButtons.Count == 0)
            {
                // Fallback: try clicking buttons inside product cards
                var cards = await page.QuerySelectorAllAsync("[class*='product'], [class*='item'], [class*='card']");
                foreach (var card in cards)
                {
                    var btn = await card.QuerySelectorAsync("button, [role=button]");
                    if (btn != null)
                    {
                        try { await btn.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); } catch {}
                        break;
                    }
                }
            }
            else
            {
                try { await addButtons[0].ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); } catch {}
            }

            await artifacts.ScreenshotAsync("after-add-to-cart");

            // Go to cart
            var cartLink = await home.FindCartLinkAsync();
            Assert.NotNull(cartLink);
            try { await cartLink!.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); } catch {}

            var cart = new CartPageModel(page);
            Assert.True(await cart.HasItemsAsync(), "Cart appears empty after adding an item.");

            // Proceed to checkout
            var checkoutButton = await cart.FindCheckoutButtonAsync();
            Assert.NotNull(checkoutButton);
            try { await checkoutButton!.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); } catch {}

            var checkout = new CheckoutPageModel(page);
            var requiredInputs = await checkout.GetRequiredInputsAsync();
            foreach (var input in requiredInputs)
            {
                var type = await input.GetAttributeAsync("type") ?? "text";
                if (type == "email") await input.FillAsync($"test_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}@example.com");
                else if (type == "tel") await input.FillAsync("555-123-4567");
                else if (type == "number") await input.FillAsync("1");
                else await input.FillAsync("Test");
            }

            var placeOrder = await checkout.FindPlaceOrderButtonAsync();
            Assert.NotNull(placeOrder);
            try { await placeOrder!.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); } catch {}

            await artifacts.ScreenshotAsync("after-checkout");
        }
        catch (Exception ex)
        {
            await artifacts.ScreenshotAsync("failure");
            await artifacts.HtmlAsync("failure-html");
            await artifacts.ReportAsync("Failed", ex.ToString());
            throw;
        }
        finally
        {
            await artifacts.StopTracingAsync();
        }
    }
}
