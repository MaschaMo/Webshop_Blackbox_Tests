using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45NoMCP.PageObjects;

/// <summary>
/// Base page class providing common functionality for all page objects
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;
    protected readonly string BaseUrl;

    protected BasePage(IPage page, string baseUrl = "http://localhost:5253/webshop.html")
    {
        Page = page;
        BaseUrl = baseUrl;
    }

    /// <summary>
    /// Navigate to the base URL
    /// </summary>
    public async Task NavigateAsync()
    {
        await Page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
    }

    /// <summary>
    /// Get page title
    /// </summary>
    public async Task<string> GetTitleAsync()
    {
        return await Page.TitleAsync();
    }

    /// <summary>
    /// Get current URL
    /// </summary>
    public string GetCurrentUrl()
    {
        return Page.Url;
    }

    /// <summary>
    /// Take a screenshot
    /// </summary>
    public async Task<byte[]> TakeScreenshotAsync(string? path = null)
    {
        var options = new PageScreenshotOptions { FullPage = true };
        if (path != null)
        {
            options.Path = path;
        }
        return await Page.ScreenshotAsync(options);
    }

    /// <summary>
    /// Wait for element to be visible
    /// </summary>
    protected async Task WaitForElementAsync(string selector, int timeoutMs = 30000)
    {
        await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
        { 
            State = WaitForSelectorState.Visible,
            Timeout = timeoutMs 
        });
    }

    /// <summary>
    /// Check if element exists on page
    /// </summary>
    protected async Task<bool> IsElementVisibleAsync(string selector)
    {
        try
        {
            var element = await Page.QuerySelectorAsync(selector);
            return element != null && await element.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Click element with retry logic
    /// </summary>
    protected async Task ClickElementAsync(string selector, int retries = 3)
    {
        for (int i = 0; i < retries; i++)
        {
            try
            {
                await Page.ClickAsync(selector, new PageClickOptions { Timeout = 10000 });
                return;
            }
            catch (TimeoutException) when (i < retries - 1)
            {
                await Task.Delay(1000);
            }
        }
    }

    /// <summary>
    /// Fill input field
    /// </summary>
    protected async Task FillInputAsync(string selector, string value)
    {
        await Page.FillAsync(selector, value);
    }

    /// <summary>
    /// Get text content of element
    /// </summary>
    protected async Task<string?> GetTextContentAsync(string selector)
    {
        return await Page.TextContentAsync(selector);
    }

    /// <summary>
    /// Get all elements matching selector
    /// </summary>
    protected async Task<IReadOnlyList<IElementHandle>> GetAllElementsAsync(string selector)
    {
        return await Page.QuerySelectorAllAsync(selector);
    }

    /// <summary>
    /// Scroll element into view
    /// </summary>
    protected async Task ScrollIntoViewAsync(string selector)
    {
        await Page.EvaluateAsync($@"
            document.querySelector('{selector}')?.scrollIntoView({{ behavior: 'smooth', block: 'center' }});
        ");
        await Task.Delay(500); // Wait for smooth scroll
    }

    /// <summary>
    /// Check if element has attribute
    /// </summary>
    protected async Task<string?> GetAttributeAsync(string selector, string attribute)
    {
        var element = await Page.QuerySelectorAsync(selector);
        return element != null ? await element.GetAttributeAsync(attribute) : null;
    }

    /// <summary>
    /// Press key on element
    /// </summary>
    protected async Task PressKeyAsync(string selector, string key)
    {
        await Page.PressAsync(selector, key);
    }

    /// <summary>
    /// Hover over element
    /// </summary>
    protected async Task HoverAsync(string selector)
    {
        await Page.HoverAsync(selector);
    }

    /// <summary>
    /// Select option from dropdown
    /// </summary>
    protected async Task SelectOptionAsync(string selector, string value)
    {
        await Page.SelectOptionAsync(selector, value);
    }

    /// <summary>
    /// Wait for navigation to complete
    /// </summary>
    protected async Task WaitForNavigationAsync()
    {
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Execute JavaScript on page
    /// </summary>
    protected async Task<T> EvaluateAsync<T>(string script)
    {
        return await Page.EvaluateAsync<T>(script);
    }

    /// <summary>
    /// Reload the page
    /// </summary>
    protected async Task ReloadAsync()
    {
        await Page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });
    }
}
