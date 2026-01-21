using System.Threading.Tasks;
using WebShopTests.BlackBox.Gemini_2._5_no_MCP.Helpers;
using WebShopTests.BlackBox.Gemini_2._5_no_MCP.PageObjects;
using Xunit;
using Microsoft.Playwright;
using FluentAssertions;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.Tests
{
    /// <summary>
    /// Tests the core shopping flow: adding to cart and checking out.
    /// </summary>
    [Trait("Model", TestCategories.Gemini25)]
    public class ShoppingFlowTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;
        private const string BaseUrl = "http://localhost:5253/";

        public ShoppingFlowTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task CompleteShoppingFlow_PositiveCase()
        {
            try
            {
                var homePage = new HomePageModel(_fixture.Page!, BaseUrl);
                await homePage.NavigateAsync("webshop.html");

                // Add item to cart
                await homePage.AddFirstProductToCartAsync();
                await _fixture.Page!.WaitForLoadStateAsync(LoadState.NetworkIdle);

                // Go to cart
                await homePage.GoToCartAsync();
                var cartPage = new CartPageModel(_fixture.Page!, BaseUrl);
                (await cartPage.GetCartItemCountAsync()).Should().Be(1);

                // Proceed to checkout
                await cartPage.ProceedToCheckoutAsync();
                var checkoutPage = new CheckoutPageModel(_fixture.Page!, BaseUrl);

                // Fill forms and submit
                await checkoutPage.FillShippingForm("Test User", "test@example.com", "123 Test St", "Testville", "12345", "USA");
                await checkoutPage.FillPaymentForm("1234567812345678", "12/25", "123");
                await checkoutPage.SubmitOrderAsync();

                // Assert success
                var successMessage = checkoutPage.SuccessMessage;
                await successMessage.IsVisibleAsync();
                (await successMessage.TextContentAsync()).Should().Contain("Order successful!");
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure(nameof(CompleteShoppingFlow_PositiveCase));
                throw;
            }
        }
    }
}
