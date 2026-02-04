using System.Threading.Tasks;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IPage page) : base(page) { }

        public ILocator SearchInput => Page.Locator("input[type='search'], input[name='q'], input[name='search']");
        public ILocator SearchButton => Page.Locator("button:has-text('Search'), button[aria-label*='search' i], button[title*='search' i]");
        public ILocator CategoryLinks => Page.Locator("a[href*='category'], nav a, .categories a");
        public ILocator FeaturedProducts => Page.Locator(".product, .product-card, [data-test='product']");

        public async Task SearchAsync(string text)
        {
            if (await SearchInput.CountAsync() > 0)
            {
                await SearchInput.First.FillAsync(text);
                if (await SearchButton.CountAsync() > 0)
                    await SearchButton.First.ClickAsync();
                else
                    await Page.Keyboard.PressAsync("Enter");
            }
        }
    }
}
