using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;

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
        var element = await Page.QuerySelectorAsync(selector);
        return element != null ? await element.TextContentAsync() : null;
    }

    /// <summary>
    /// Get all elements matching selector
    /// </summary>
    protected async Task<IReadOnlyList<IElementHandle>> GetElementsAsync(string selector)
    {
        return await Page.QuerySelectorAllAsync(selector);
    }

    /// <summary>
    /// Check accessibility violations using built-in checks
    /// </summary>
    public async Task<List<string>> CheckAccessibilityAsync()
    {
        var violations = new List<string>();

        // Check for images without alt text
        var images = await Page.QuerySelectorAllAsync("img:not([alt])");
        if (images.Count > 0)
        {
            violations.Add($"Found {images.Count} images without alt text");
        }

        // Check for buttons without accessible names
        var buttons = await Page.QuerySelectorAllAsync("button:not([aria-label]):not([title])");
        foreach (var button in buttons)
        {
            var text = await button.TextContentAsync();
            if (string.IsNullOrWhiteSpace(text))
            {
                violations.Add("Found button without accessible name");
            }
        }

        // Check for form inputs without labels
        var inputs = await Page.QuerySelectorAllAsync("input:not([aria-label]):not([aria-labelledby])");
        foreach (var input in inputs)
        {
            var id = await input.GetAttributeAsync("id");
            if (!string.IsNullOrEmpty(id))
            {
                var label = await Page.QuerySelectorAsync($"label[for='{id}']");
                if (label == null)
                {
                    violations.Add($"Found input without associated label: {id}");
                }
            }
        }

        return violations;
    }

    /// <summary>
    /// Test keyboard navigation
    /// </summary>
    public async Task<bool> TestKeyboardNavigationAsync()
    {
        try
        {
            // Tab through focusable elements
            await Page.Keyboard.PressAsync("Tab");
            await Task.Delay(100);
            
            var focusedElement = await Page.EvaluateAsync<string>("document.activeElement.tagName");
            return !string.IsNullOrEmpty(focusedElement);
        }
        catch
        {
            return false;
        }
    }
}
