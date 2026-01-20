using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5NoMCP.PageObjects;

public class HomePageModel : BasePage
{
    public HomePageModel(IPage page) : base(page) {}

    public async Task<IReadOnlyList<IElementHandle>> GetClickableElementsAsync()
    {
        // Common clickable element selectors
        var selectors = new[]
        {
            "a[href]",
            "button",
            "[role=button]",
            "input[type=submit]",
            "input[type=button]",
            "[onclick]",
            "[tabindex]",
        };
        var results = new List<IElementHandle>();
        foreach (var s in selectors)
        {
            var els = await Page.QuerySelectorAllAsync(s);
            foreach (var el in els)
            {
                // Filter invisible or disabled
                var visible = await el.IsVisibleAsync();
                var disabled = await el.GetAttributeAsync("disabled");
                if (visible && disabled == null)
                {
                    results.Add(el);
                }
            }
        }
        return results;
    }

    public async Task<IReadOnlyList<IElementHandle>> GetFormInputsAsync()
    {
        var selectors = new[]
        {
            "input[type=text]",
            "input[type=email]",
            "input[type=tel]",
            "input[type=number]",
            "input[type=search]",
            "textarea",
            "select"
        };
        var list = new List<IElementHandle>();
        foreach (var s in selectors)
        {
            var els = await Page.QuerySelectorAllAsync(s);
            list.AddRange(els);
        }
        return list;
    }

    public async Task<IReadOnlyList<IElementHandle>> GetAddToCartButtonsAsync()
    {
        // Heuristics: buttons/links with text indicating add-to-cart (English/German)
        var candidates = await Page.QuerySelectorAllAsync("button, a[role=button], [role=button], [class*='add'], [class*='cart'], [id*='add'], [id*='cart'], [aria-label*='add'], [aria-label*='cart']");
        var keywords = new[]
        {
            "add to cart","add","buy","purchase",
            "warenkorb","in den warenkorb","kaufen","bestellen","hinzufügen"
        };
        var list = new List<IElementHandle>();
        foreach (var el in candidates)
        {
            var visible = await el.IsVisibleAsync();
            var text = (await el.TextContentAsync())?.ToLowerInvariant() ?? string.Empty;
            var aria = (await el.GetAttributeAsync("aria-label"))?.ToLowerInvariant() ?? string.Empty;
            var id = (await el.GetAttributeAsync("id"))?.ToLowerInvariant() ?? string.Empty;
            var cls = (await el.GetAttributeAsync("class"))?.ToLowerInvariant() ?? string.Empty;
            if (visible && (keywords.Any(k => text.Contains(k) || aria.Contains(k)) || id.Contains("cart") || cls.Contains("cart") || id.Contains("add") || cls.Contains("add")))
            {
                list.Add(el);
            }
        }
        return list;
    }

    public async Task<IElementHandle?> FindCartLinkAsync()
    {
        var links = await Page.QuerySelectorAllAsync("a, button, [role=button]");
        foreach (var el in links)
        {
            var text = (await el.TextContentAsync())?.ToLowerInvariant() ?? string.Empty;
            if (text.Contains("cart") || text.Contains("basket") || text.Contains("warenkorb"))
            {
                return el;
            }
        }
        return null;
    }

    public async Task<IElementHandle?> FindCheckoutLinkAsync()
    {
        var links = await Page.QuerySelectorAllAsync("a, button, [role=button]");
        foreach (var el in links)
        {
            var text = (await el.TextContentAsync())?.ToLowerInvariant() ?? string.Empty;
            if (text.Contains("checkout") || text.Contains("pay") || text.Contains("zur kasse") || text.Contains("kasse") || text.Contains("bezahlen"))
            {
                return el;
            }
        }
        return null;
    }

    public async Task<IReadOnlyList<IElementHandle>> GetImagesAsync()
    {
        return await Page.QuerySelectorAllAsync("img");
    }
}
