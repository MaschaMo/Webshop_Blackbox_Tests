using Microsoft.Playwright;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5.PageObjects
{
    public class HomePage
    {
        private readonly IPage _page;

        public HomePage(IPage page)
        {
            _page = page;
        }

        public async Task GoToAsync()
        {
            await _page.GotoAsync(BaseTest.BaseUrl);
        }

        public ILocator GetProductByName(string name)
        {
            return _page.Locator($".card-title:has-text(\"{name}\")");
        }

        public async Task AddToCart(string productName)
        {
            var product = GetProductByName(productName).Locator("xpath=../..");
            await product.Locator("button:has-text('Add to cart')").ClickAsync();
        }

        public async Task GoToCart()
        {
            await _page.Locator("a:has-text('Cart')").ClickAsync();
        }
    }
}
