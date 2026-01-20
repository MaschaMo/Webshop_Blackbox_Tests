using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5NoMCP.PageObjects;

public abstract class BasePage
{
    protected readonly IPage Page;
    protected readonly string BaseUrl = "http://localhost:5253/webshop.html";

    protected BasePage(IPage page)
    {
        Page = page;
    }

    public async Task NavigateAsync()
    {
        await Page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await DismissCommonOverlaysAsync();
    }

    protected async Task WaitVisibleAsync(string selector, int timeoutMs = 15000)
    {
        await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
    }

    protected async Task<bool> ExistsAsync(string selector)
    {
        var el = await Page.QuerySelectorAsync(selector);
        return el != null && await el.IsVisibleAsync();
    }

    protected async Task ClickAsync(string selector)
    {
        await Page.ClickAsync(selector, new PageClickOptions { Timeout = 10000 });
    }

    protected async Task FillAsync(string selector, string value)
    {
        await Page.FillAsync(selector, value);
    }

    protected async Task<string?> AttrAsync(string selector, string attr)
    {
        var el = await Page.QuerySelectorAsync(selector);
        return el != null ? await el.GetAttributeAsync(attr) : null;
    }

    protected async Task<IReadOnlyList<IElementHandle>> AllAsync(string selector)
    {
        return await Page.QuerySelectorAllAsync(selector);
    }

    /// <summary>
    /// Try to dismiss common overlays/cookie banners that block interactions
    /// </summary>
    public async Task DismissCommonOverlaysAsync()
    {
        var overlayContainers = new[]
        {
            "[class*='cookie']",
            "[id*='cookie']",
            "[class*='consent']",
            "[id*='consent']",
            "[class*='overlay']",
            "[id*='overlay']"
        };

        var acceptKeywords = new[]
        {
            "accept","agree","ok","close","got it",
            "akzeptieren","zustimmen","ok","schließen","verstanden"
        };

        try
        {
            // Search within known containers first
            foreach (var containerSel in overlayContainers)
            {
                var container = await Page.QuerySelectorAsync(containerSel);
                if (container != null)
                {
                    var buttons = await container.QuerySelectorAllAsync("button, a, [role=button]");
                    foreach (var b in buttons)
                    {
                        var text = (await b.TextContentAsync())?.ToLowerInvariant() ?? string.Empty;
                        if (acceptKeywords.Any(k => text.Contains(k)))
                        {
                            try { await b.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); }
                            catch { }
                        }
                    }
                }
            }

            // Fallback: global scan for accept-like buttons
            var globals = await Page.QuerySelectorAllAsync("button, a, [role=button]");
            foreach (var b in globals)
            {
                var text = (await b.TextContentAsync())?.ToLowerInvariant() ?? string.Empty;
                if (acceptKeywords.Any(k => text.Contains(k)))
                {
                    try { await b.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); }
                    catch { }
                }
            }
        }
        catch { /* ignore dismissal errors */ }
    }
}
