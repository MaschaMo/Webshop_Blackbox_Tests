using Microsoft.Playwright;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5.PageObjects
{
    public class CartPage
    {
        private readonly IPage _page;

        public CartPage(IPage page)
        {
            _page = page;
        }

        public ILocator GetCartItemByName(string name)
        {
            return _page.Locator($".cart-item:has-text(\"{name}\")");
        }

        public async Task Checkout()
        {
            await _page.Locator("button:has-text('Checkout')").ClickAsync();
        }
    }
}
