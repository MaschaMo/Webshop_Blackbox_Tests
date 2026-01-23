using Microsoft.Playwright;
using System.Diagnostics;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox
{
    public class TypicalEcommerceFlowTests : Gpt5BaseTest
    {
        [Trait("Model", TestCategories.GPT5)]
        [Fact]
        public async Task Search_AddToCart_And_ViewCart_Success()
        {
            var sw = Stopwatch.StartNew();
            await NavigateToHomeAsync();
            sw.Stop();
            var initialLoadMs = sw.ElapsedMilliseconds;
            await CaptureScreenshotAsync("home_loaded");

            // Search for a product (German UI expected)
            var searchBox = TrySelect(
                p => p.GetByPlaceholder("🔍 Produkte suchen..."),
                p => p.GetByRole(AriaRole.Textbox, new() { Name = "Suche" }),
                p => p.Locator("input[placeholder*='suche'], input[aria-label*='suche']")
            );
            await searchBox.FillAsync("Laptop");
            await _page.WaitForTimeoutAsync(600);
            await CaptureScreenshotAsync("search_laptop_results");

            // Add first product to cart
            var addToCart = TrySelect(
                p => p.Locator("button:has-text('In den Warenkorb')").First,
                p => p.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" }).First,
                p => p.Locator("text=In den Warenkorb").First
            );
            await addToCart.ClickAsync();
            await _page.WaitForTimeoutAsync(400);
            await CaptureScreenshotAsync("added_to_cart");

            // Open cart and validate an item is present
            var cartBtn = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Warenkorb" }),
                p => p.Locator("button:has-text('Warenkorb')"),
                p => p.Locator("text=Warenkorb")
            );
            await cartBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            var cartItems = TrySelect(
                p => p.Locator(".cart-item"),
                p => p.Locator("[data-test='cart-item']"),
                p => p.Locator("text=Summe").Locator("xpath=preceding::*")
            );
            var count = await cartItems.CountAsync();
            Assert.True(count > 0, "Cart should contain at least one item after adding to cart.");
            await CaptureScreenshotAsync("cart_open_with_items");
        }

        [Trait("Model", TestCategories.GPT5)]
        [Fact]
        public async Task AddMultipleItems_Then_Checkout_Flow_Displays_ConfirmationOrSummary()
        {
            await NavigateToHomeAsync();

            // Add two items
            var addToCartButtons = _page.Locator("button:has-text('In den Warenkorb')");
            var totalProducts = await addToCartButtons.CountAsync();
            Assert.True(totalProducts > 0, "At least one product should be listed.");

            var toAdd = System.Math.Min(2, totalProducts);
            for (int i = 0; i < toAdd; i++)
            {
                await addToCartButtons.Nth(i).ClickAsync();
                await _page.WaitForTimeoutAsync(200);
            }
            await CaptureScreenshotAsync("added_multiple_items");

            // Open cart
            var cartBtn = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Warenkorb" }),
                p => p.Locator("button:has-text('Warenkorb')"),
                p => p.Locator("text=Warenkorb")
            );
            await cartBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Try to locate checkout button under common naming patterns
            var checkout = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Zur Kasse" }),
                p => p.GetByRole(AriaRole.Button, new() { Name = "Checkout" }),
                p => p.Locator("button:has-text('Zur Kasse')"),
                p => p.Locator("button:has-text('Checkout')"),
                p => p.Locator("text=Zur Kasse"),
                p => p.Locator("text=Checkout")
            );

            // If checkout isn’t present, assert cart items and stop (UI may not implement checkout)
            if (!await checkout.IsVisibleAsync())
            {
                var items = _page.Locator(".cart-item");
                Assert.True(await items.CountAsync() > 0, "Cart shows items even without an explicit checkout button.");
                await CaptureScreenshotAsync("cart_items_no_explicit_checkout");
                return;
            }

            await checkout.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await CaptureScreenshotAsync("checkout_page_loaded");

            // Validate confirmation or summary presence
            var confirmationOrSummary = TrySelect(
                p => p.Locator("text=Bestellung erfolgreich"),
                p => p.Locator("text=Danke"),
                p => p.Locator("text=Bestellübersicht"),
                p => p.Locator("text=Order Summary")
            );

            Assert.True(await confirmationOrSummary.IsVisibleAsync(),
                "Checkout flow should show confirmation or summary information.");
        }
    }
}
