using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5NoMCP.PageObjects;

public class CartPageModel : BasePage
{
    public CartPageModel(IPage page) : base(page) {}

    public async Task<bool> HasItemsAsync()
    {
        // Heuristics: look for rows or list items
        var rows = await Page.QuerySelectorAllAsync(".cart-item, .item, tr, li");
        return rows.Count > 0;
    }

    public async Task<IElementHandle?> FindCheckoutButtonAsync()
    {
        var candidates = await Page.QuerySelectorAllAsync("button, a, [role=button]");
        foreach (var el in candidates)
        {
            var text = (await el.TextContentAsync())?.ToLowerInvariant() ?? string.Empty;
            if (text.Contains("checkout") || text.Contains("pay")) return el;
        }
        return null;
    }
}
