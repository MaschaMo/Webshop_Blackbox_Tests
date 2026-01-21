using Microsoft.Playwright;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.PageObjects
{
    /// <summary>
    /// Page Object Model for the Home Page.
    /// Encapsulates locators and actions related to the home page.
    /// </summary>
    public class HomePageModel : BasePage
    {
        public HomePageModel(IPage page, string baseUrl) : base(page, baseUrl) { }

        public ILocator ProductLinks => _page.Locator(".product-item a");
        public ILocator AddToCartButtons => _page.Locator("button.add-to-cart");
        public ILocator CartLink => _page.Locator("a[href='cart.html']");
        public ILocator SearchInput => _page.Locator("input[type='search']");
        public ILocator SearchButton => _page.Locator("button[type='submit']");

        public async Task AddFirstProductToCartAsync()
        {
            await AddToCartButtons.First.ClickAsync();
        }

        public async Task GoToCartAsync()
        {
            await CartLink.ClickAsync();
        }

        public async Task<int> GetNumberOfProductsAsync()
        {
            return await ProductLinks.CountAsync();
        }
    }
}
