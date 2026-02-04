using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Threading.Tasks;
using WebShopTests.BlackBox.Gemini_2._5.PageObjects;

namespace WebShopTests.BlackBox.Gemini_2._5
{
    [TestFixture]
    public class EcommerceTests : BaseTest
    {
        [Test]
        [Category(TestCategories.Gemini_2_5)]
        public async Task Typical_Ecommerce_Flow_AddToCart_And_Checkout()
        {
            var homePage = new HomePage(Page);
            await homePage.GoToAsync();
            await homePage.AddToCart("Laptop");
            await homePage.GoToCart();

            var cartPage = new CartPage(Page);
            await Expect(cartPage.GetCartItemByName("Laptop")).ToBeVisibleAsync();
            await cartPage.Checkout();

            var checkoutPage = new CheckoutPage(Page);
            await checkoutPage.FillShippingDetails("Test User", "123 Test St", "Testville", "12345");
            await checkoutPage.CompleteOrder();

            await Expect(checkoutPage.GetSuccessMessage()).ToBeVisibleAsync();
        }
    }
}
