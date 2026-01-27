using Microsoft.Playwright;

namespace WebShopTests.BlackBox.Claude_Sonnet45_PromptC.PageObjects;

/// <summary>
/// Base page object providing common functionality for all pages
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;
    protected readonly string BaseUrl;

    protected BasePage(IPage page, string baseUrl)
    {
        Page = page;
        BaseUrl = baseUrl;
    }

    /// <summary>
    /// Navigate to a specific URL
    /// </summary>
    public async Task NavigateToAsync(string url)
    {
        await Page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
    }

    /// <summary>
    /// Wait for the page to be fully loaded
    /// </summary>
    public async Task WaitForPageLoadAsync()
    {
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Get all clickable elements on the page
    /// </summary>
    public async Task<IReadOnlyList<IElementHandle>> GetAllClickableElementsAsync()
    {
        var selectors = new[]
        {
            "a[href]",
            "button:not([disabled])",
            "input[type='submit']:not([disabled])",
            "input[type='button']:not([disabled])",
            "[role='button']:not([disabled])",
            "[onclick]"
        };

        var allElements = new List<IElementHandle>();
        foreach (var selector in selectors)
        {
            var elements = await Page.QuerySelectorAllAsync(selector);
            allElements.AddRange(elements);
        }

        return allElements.AsReadOnly();
    }

    /// <summary>
    /// Get all form inputs on the page
    /// </summary>
    public async Task<IReadOnlyList<IElementHandle>> GetAllFormInputsAsync()
    {
        var selectors = new[]
        {
            "input:not([type='submit']):not([type='button']):not([disabled])",
            "textarea:not([disabled])",
            "select:not([disabled])"
        };

        var allInputs = new List<IElementHandle>();
        foreach (var selector in selectors)
        {
            var elements = await Page.QuerySelectorAllAsync(selector);
            allInputs.AddRange(elements);
        }

        return allInputs.AsReadOnly();
    }

    /// <summary>
    /// Take a screenshot with a descriptive name
    /// </summary>
    public async Task TakeScreenshotAsync(string name)
    {
        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = $"screenshots/{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png",
            FullPage = true
        });
    }

    /// <summary>
    /// Get the current page title
    /// </summary>
    public async Task<string> GetTitleAsync()
    {
        return await Page.TitleAsync();
    }

    /// <summary>
    /// Get the current page URL
    /// </summary>
    public string GetCurrentUrl()
    {
        return Page.Url;
    }

    /// <summary>
    /// Check if an element is visible
    /// </summary>
    public async Task<bool> IsElementVisibleAsync(string selector)
    {
        try
        {
            var element = await Page.QuerySelectorAsync(selector);
            if (element == null) return false;
            return await element.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Wait for a selector to be visible
    /// </summary>
    public async Task WaitForSelectorAsync(string selector, int timeoutMs = 5000)
    {
        await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
        { 
            Timeout = timeoutMs,
            State = WaitForSelectorState.Visible
        });
    }
}
