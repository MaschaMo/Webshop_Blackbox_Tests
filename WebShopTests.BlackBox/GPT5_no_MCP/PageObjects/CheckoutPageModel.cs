using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5NoMCP.PageObjects;

public class CheckoutPageModel : BasePage
{
    public CheckoutPageModel(IPage page) : base(page) {}

    public async Task<IReadOnlyList<IElementHandle>> GetRequiredInputsAsync()
    {
        var selectors = new[] { "input[required]", "textarea[required]", "select[required]" };
        var list = new List<IElementHandle>();
        foreach (var s in selectors)
        {
            var els = await Page.QuerySelectorAllAsync(s);
            list.AddRange(els);
        }
        return list;
    }

    public async Task<IElementHandle?> FindPlaceOrderButtonAsync()
    {
        var candidates = await Page.QuerySelectorAllAsync("button, [role=button], input[type=submit]");
        foreach (var el in candidates)
        {
            var text = (await el.TextContentAsync())?.ToLowerInvariant() ?? string.Empty;
            if (text.Contains("place order") || text.Contains("confirm") || text.Contains("pay")) return el;
        }
        return null;
    }
}
