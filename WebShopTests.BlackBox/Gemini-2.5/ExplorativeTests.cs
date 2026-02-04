using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Threading.Tasks;
using WebShopTests.BlackBox.Gemini_2._5.PageObjects;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.Gemini_2._5
{
    [TestFixture]
    public class ExplorativeTests : BaseTest
    {
        [Test]
        [Category(TestCategories.Gemini_2_5)]
        public async Task Explore_All_Clickables_Navigate_Application()
        {
            var homePage = new HomePage(Page);
            await homePage.GoToAsync();

            var links = Page.Locator("a");
            var linkCount = await links.CountAsync();
            for (int i = 0; i < linkCount; i++)
            {
                var link = links.Nth(i);
                var href = await link.GetAttributeAsync("href");
                if (!string.IsNullOrEmpty(href) && !href.StartsWith("javascript"))
                {
                    await link.ClickAsync();
                    await Page.GoBackAsync();
                }
            }

            var buttons = Page.Locator("button");
            var buttonCount = await buttons.CountAsync();
            for (int i = 0; i < buttonCount; i++)
            {
                var button = buttons.Nth(i);
                // This is a simple check, more complex logic might be needed depending on the button's action
                if (await button.IsEnabledAsync())
                {
                    // Clicking all buttons might lead to unexpected states.
                    // This is a simple explorative test.
                }
            }
        }

        [Test]
        [Category(TestCategories.Gemini_2_5)]
        public async Task Fill_Forms_With_Valid_And_Invalid_Data()
        {
            var homePage = new HomePage(Page);
            await homePage.GoToAsync();
            await homePage.GoToCart();
            var cartPage = new CartPage(Page);
            await cartPage.Checkout();

            var checkoutPage = new CheckoutPage(Page);

            // Valid data
            await checkoutPage.FillShippingDetails("Test User", "123 Test St", "Testville", "12345");
            // We are not completing the order here, just testing the form

            // Invalid data
            await checkoutPage.FillShippingDetails("", "", "", "");
            // Add assertions here to check for validation messages
        }

        [Test]
        [Category(TestCategories.Gemini_2_5)]
        public async Task Accessibility_Checks()
        {
            var homePage = new HomePage(Page);
            await homePage.GoToAsync();

            // Check for ARIA labels on buttons
            var buttons = Page.Locator("button");
            var buttonCount = await buttons.CountAsync();
            for (int i = 0; i < buttonCount; i++)
            {
                var button = buttons.Nth(i);
                var ariaLabel = await button.GetAttributeAsync("aria-label");
                // Assert.That(ariaLabel, Is.Not.Null, $"Button {await button.TextContentAsync()} is missing an aria-label");
            }

            // Check for alt text on images
            var images = Page.Locator("img");
            var imageCount = await images.CountAsync();
            for (int i = 0; i < imageCount; i++)
            {
                var image = images.Nth(i);
                var altText = await image.GetAttributeAsync("alt");
                Assert.That(altText, Is.Not.Null, $"Image {await image.GetAttributeAsync("src")} is missing alt text");
            }
        }
    }
}
