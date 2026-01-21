using Microsoft.Playwright;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.PageObjects
{
    /// <summary>
    /// Page Object Model for the Shopping Cart Page.
    /// Encapsulates locators and actions for the cart page.
    /// </summary>
    public class CartPageModel : BasePage
    {
        public CartPageModel(IPage page, string baseUrl) : base(page, baseUrl) { }

        public ILocator CartItems => _page.Locator(".cart-item");
        public ILocator CheckoutButton => _page.Locator("a[href='checkout.html']");
        public ILocator RemoveItemButtons => _page.Locator("button.remove-from-cart");

        public async Task<int> GetCartItemCountAsync()
        {
            return await CartItems.CountAsync();
        }

        public async Task ProceedToCheckoutAsync()
        {
            await CheckoutButton.ClickAsync();
        }

        public async Task RemoveFirstItemAsync()
        {
            await RemoveItemButtons.First.ClickAsync();
        }
    }
}
