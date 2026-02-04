using Microsoft.Playwright;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5.PageObjects
{
    public class CheckoutPage
    {
        private readonly IPage _page;

        public CheckoutPage(IPage page)
        {
            _page = page;
        }

        public async Task FillShippingDetails(string name, string address, string city, string zip)
        {
            await _page.Locator("#name").FillAsync(name);
            await _page.Locator("#address").FillAsync(address);
            await _page.Locator("#city").FillAsync(city);
            await _page.Locator("#zip").FillAsync(zip);
        }

        public async Task CompleteOrder()
        {
            await _page.Locator("button:has-text('Complete Order')").ClickAsync();
        }

        public ILocator GetSuccessMessage()
        {
            return _page.Locator("h2:has-text('Order successful!')");
        }
    }
}
