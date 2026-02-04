using System.Threading.Tasks;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Pages
{
    public class ProductPage : BasePage
    {
        public ProductPage(IPage page) : base(page) { }

        public ILocator AddToCartButton => Page.Locator("button:has-text('Add to cart'), button:has-text('Add To Cart'), [data-test='add-to-cart']");
        public ILocator QuantityInput => Page.Locator("input[type='number'][name*='quantity' i], input[name='quantity']");
        public ILocator Price => Page.Locator(".price, [data-test='price']");

        public async Task AddToCartAsync(int quantity = 1)
        {
            if (await QuantityInput.CountAsync() > 0)
            {
                await QuantityInput.FillAsync(quantity.ToString());
            }
            if (await AddToCartButton.CountAsync() > 0)
            {
                await AddToCartButton.ClickAsync();
            }
        }
    }
}
