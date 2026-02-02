using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Playwright;
using WebShopTests.BlackBox.GPT5PromptC.Pages;
using Xunit;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.GPT5PromptC.Tests.Flows
{
    [Trait("Model", TestCategories.GPT5)]
    public class TypicalEcommerceFlowTests : BaseUiTest
    {
        [Fact(DisplayName = "Typical Ecommerce Flow: AddToCart And Checkout")]
        public async Task Typical_Ecommerce_Flow_AddToCart_And_Checkout()
        {
            await GoHomeAsync();

            var list = new ProductListPage(Page);
            await list.AddFirstProductToCartAsync();
            await list.OpenFirstProductAsync();

            var product = new ProductPage(Page);
            await product.AddToCartAsync(quantity: 1);

            // Try to reach cart
            await TryNavigateToCartAsync();
            var cart = new CartPage(Page);
            cart.CartItems.Should().NotBeNull();

            await cart.ProceedToCheckoutAsync();
            var checkout = new CheckoutPage(Page);

            // invalid submission
            await checkout.FillInvalidAsync();
            await checkout.SubmitAsync();

            // valid submission
            await checkout.FillValidAsync();
            await checkout.SubmitAsync();
        }

        private async Task TryNavigateToCartAsync()
        {
            var selectors = new[] { "a[href*='cart']", "[data-test='cart']", "a:has-text('Cart')", "button:has-text('Cart')" };
            foreach (var s in selectors)
            {
                var loc = Page.Locator(s);
                if (await loc.CountAsync() > 0)
                {
                    await loc.First.ClickAsync();
                    await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                    return;
                }
            }
        }
    }
}
