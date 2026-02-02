using System.Threading.Tasks;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Pages
{
    public class ProductListPage : BasePage
    {
        public ProductListPage(IPage page) : base(page) { }

        public ILocator ProductCards => Page.Locator(".product, .product-card, .item, [data-test='product']");
        public ILocator AddToCartButtons => Page.Locator("button:has-text('Add to cart'), button:has-text('Add To Cart'), button[aria-label*='add' i]");
        public ILocator ProductLinks => Page.Locator("a[href*='product'], a:has(.product), .product a, .product-card a");

        public async Task OpenFirstProductAsync()
        {
            if (await ProductLinks.CountAsync() > 0)
                await ProductLinks.First.ClickAsync(new LocatorClickOptions { Force = true });
            else if (await ProductCards.CountAsync() > 0)
                await ProductCards.First.ClickAsync(new LocatorClickOptions { Force = true });
        }

        public async Task AddFirstProductToCartAsync()
        {
            if (await AddToCartButtons.CountAsync() > 0)
                await AddToCartButtons.First.ClickAsync();
        }
    }
}
