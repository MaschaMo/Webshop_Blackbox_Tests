using Microsoft.Playwright;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox
{
    public class ExploratoryNavigationTests : Gpt5BaseTest
    {
        [Trait("Model", TestCategories.GPT5)]
        [Fact]
        public async Task BackButton_Behavior_After_AddToCart()
        {
            await NavigateToHomeAsync();

            // Add first visible product to cart
            var addToCart = await SelectAsync(
                p => p.Locator("button:has-text('In den Warenkorb')"),
                p => p.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" }),
                p => p.Locator("text=In den Warenkorb")
            );
            try { await addToCart.HoverAsync(new() { Force = true }); } catch { }
            await ClickSmartAsync(addToCart);
            await _page.WaitForTimeoutAsync(300);
            await CaptureScreenshotAsync("cart_added_before_back");

            // Navigate away if a product details link exists; otherwise simulate back
            var detailsLink = TrySelect(
                p => p.GetByRole(AriaRole.Link, new() { Name = "Details" }),
                p => p.Locator("a:has-text('Details')")
            );

            if (await detailsLink.IsVisibleAsync())
            {
                await detailsLink.ClickAsync();
                await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            }

            await _page.GoBackAsync();
            await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await CaptureScreenshotAsync("after_back_navigation");

            // Open cart to verify state remains consistent
            var cartBtn = await SelectAsync(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Warenkorb" }),
                p => p.GetByText("Warenkorb"),
                p => p.Locator("button:has-text('Warenkorb')"),
                p => p.Locator("text=Warenkorb"),
                p => p.Locator(".cart-btn, #cart, #cart-button"),
                p => p.Locator("[aria-label*='Warenkorb' i], [title*='Warenkorb' i], img[alt*='Warenkorb' i]")
            );
            await ClickSmartAsync(cartBtn);

            var cartItems = _page.Locator(".cart-item");
            Assert.True(await cartItems.CountAsync() >= 1, "Cart should retain at least one item after back navigation.");
        }

        [Trait("Model", TestCategories.GPT5)]
        [Fact]
        public async Task Refresh_During_Transaction_DoesNotCrash_App()
        {
            await NavigateToHomeAsync();

            var addToCart = TrySelect(
                p => p.Locator("button:has-text('In den Warenkorb')").First,
                p => p.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" }).First,
                p => p.Locator("text=In den Warenkorb").First
            );
            await addToCart.ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            await _page.ReloadAsync(new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await CaptureScreenshotAsync("after_refresh");

            // App should still respond to interactions
            var searchBox = TrySelect(
                p => p.GetByPlaceholder("🔍 Produkte suchen..."),
                p => p.GetByRole(AriaRole.Textbox, new() { Name = "Suche" }),
                p => p.Locator("input[placeholder*='suche']")
            );
            await searchBox.FillAsync("Test");
            await _page.WaitForTimeoutAsync(300);

            Assert.True(await searchBox.IsVisibleAsync(), "Search box remains interactive after refresh.");
        }
    }
}
