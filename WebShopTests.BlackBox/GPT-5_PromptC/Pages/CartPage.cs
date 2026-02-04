using System.Threading.Tasks;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Pages
{
    public class CartPage : BasePage
    {
        public CartPage(IPage page) : base(page) { }

        public ILocator CartItems => Page.Locator(".cart-item, [data-test='cart-item']");
        public ILocator CheckoutButton => Page.Locator("a:has-text('Checkout'), button:has-text('Checkout'), [data-test='checkout']");

        public async Task ProceedToCheckoutAsync()
        {
            if (await CheckoutButton.CountAsync() > 0)
                await CheckoutButton.First.ClickAsync();
        }
    }
}
