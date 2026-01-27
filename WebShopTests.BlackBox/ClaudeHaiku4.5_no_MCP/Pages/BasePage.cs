using Microsoft.Playwright;
using FluentAssertions;

namespace WebShopTests.BlackBox.Pages
{
    /// <summary>
    /// Base page object providing common functionality for all pages
    /// </summary>
    public class BasePage
    {
        protected readonly IPage Page;
        protected readonly string BaseUrl = "http://localhost:5253/webshop.html";

        public BasePage(IPage page)
        {
            Page = page ?? throw new ArgumentNullException(nameof(page));
        }

        /// <summary>
        /// Navigate to the base URL
        /// </summary>
        public async Task NavigateAsync()
        {
            await Page.GotoAsync(BaseUrl);
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        /// <summary>
        /// Get all visible interactive elements
        /// </summary>
        public async Task<List<ILocator>> GetAllClickableElementsAsync()
        {
            var clickables = new List<ILocator>();
            var selectors = new[] { "button", "a", "input[type='button']", "input[type='submit']", "[role='button']" };

            foreach (var selector in selectors)
            {
                var elements = Page.Locator(selector);
                var count = await elements.CountAsync();

                for (int i = 0; i < count; i++)
                {
                    var element = elements.Nth(i);
                    var isVisible = await element.IsVisibleAsync();
                    if (isVisible)
                    {
                        clickables.Add(element);
                    }
                }
            }

            return clickables;
        }

        /// <summary>
        /// Get all form input fields
        /// </summary>
        public async Task<List<ILocator>> GetAllFormFieldsAsync()
        {
            var fields = new List<ILocator>();
            var selectors = new[] { "input", "textarea", "select" };

            foreach (var selector in selectors)
            {
                var elements = Page.Locator(selector);
                var count = await elements.CountAsync();

                for (int i = 0; i < count; i++)
                {
                    var element = elements.Nth(i);
                    var isVisible = await element.IsVisibleAsync();
                    if (isVisible)
                    {
                        fields.Add(element);
                    }
                }
            }

            return fields;
        }

        /// <summary>
        /// Take screenshot on failure
        /// </summary>
        public async Task TakeScreenshotAsync(string testName)
        {
            var screenshotDir = Path.Combine(AppContext.BaseDirectory, "test-failures", "screenshots");
            Directory.CreateDirectory(screenshotDir);
            var filename = Path.Combine(screenshotDir, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = filename });
        }

        /// <summary>
        /// Record trace for debugging
        /// </summary>
        public async Task StartTraceAsync(string traceName)
        {
            var traceDir = Path.Combine(AppContext.BaseDirectory, "test-failures", "traces");
            Directory.CreateDirectory(traceDir);
            var tracePath = Path.Combine(traceDir, $"{traceName}_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
            await Page.Context.Tracing.StartAsync(new TracingStartOptions());
        }

        /// <summary>
        /// Stop trace recording
        /// </summary>
        public async Task StopTraceAsync(string traceName)
        {
            var traceDir = Path.Combine(AppContext.BaseDirectory, "test-failures", "traces");
            Directory.CreateDirectory(traceDir);
            var tracePath = Path.Combine(traceDir, $"{traceName}_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
            await Page.Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
        }

        /// <summary>
        /// Wait for element and click with retry
        /// </summary>
        public async Task SafeClickAsync(string selector, int maxRetries = 3)
        {
            var locator = Page.Locator(selector);
            int retries = 0;

            while (retries < maxRetries)
            {
                try
                {
                    await locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
                    await locator.ClickAsync();
                    return;
                }
                catch (PlaywrightException)
                {
                    retries++;
                    if (retries >= maxRetries)
                        throw;
                    await Page.WaitForTimeoutAsync(500);
                }
            }
        }

        /// <summary>
        /// Fill form field with retry logic
        /// </summary>
        public async Task SafeFillAsync(string selector, string value)
        {
            var locator = Page.Locator(selector);
            await locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
            await locator.FillAsync(value);
        }

        /// <summary>
        /// Get page title
        /// </summary>
        public async Task<string> GetPageTitleAsync()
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
        /// Check accessibility: ARIA labels
        /// </summary>
        public async Task<List<string>> GetElementsWithoutAriaLabelAsync()
        {
            var elementsWithoutAria = new List<string>();
            var interactiveElements = await Page.QuerySelectorAllAsync("button, a, input, [role='button']");

            foreach (var element in interactiveElements)
            {
                var ariaLabel = await element.GetAttributeAsync("aria-label");
                var title = await element.GetAttributeAsync("title");
                var text = await element.TextContentAsync();

                if (string.IsNullOrWhiteSpace(ariaLabel) && string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(text))
                {
                    var html = await element.InnerHTMLAsync();
                    elementsWithoutAria.Add(html.Substring(0, Math.Min(100, html.Length)));
                }
            }

            return elementsWithoutAria;
        }

        /// <summary>
        /// Check keyboard navigation
        /// </summary>
        public async Task<bool> IsKeyboardNavigableAsync(string selector)
        {
            var locator = Page.Locator(selector);
            var tabindex = await locator.GetAttributeAsync("tabindex");
            var isButton = await locator.EvaluateAsync<bool>("el => ['BUTTON', 'A', 'INPUT'].includes(el.tagName) || el.hasAttribute('role')");
            
            return isButton || (tabindex != null && !tabindex.Equals("-1"));
        }

        /// <summary>
        /// Wait for specific condition
        /// </summary>
        public async Task WaitForConditionAsync(Func<Task<bool>> condition, int timeoutMs = 5000)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                if (await condition())
                    return;
                await Page.WaitForTimeoutAsync(100);
            }
            throw new TimeoutException($"Condition not met within {timeoutMs}ms");
        }
    }
}
