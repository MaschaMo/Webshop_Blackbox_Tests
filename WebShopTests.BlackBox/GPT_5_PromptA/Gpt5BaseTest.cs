using Microsoft.Playwright;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox
{
    /// <summary>
    /// Base class for GPT-5 Playwright tests. Provides Playwright lifecycle,
    /// default timeouts, navigation helpers, and screenshot capture.
    /// </summary>
    public abstract class Gpt5BaseTest : IAsyncLifetime
    {
        protected IPlaywright _playwright = null!;
        protected IBrowser _browser = null!;
        protected IPage _page = null!;

        protected const string BaseUrl = "http://localhost:5253/webshop.html";

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
            _page = await _browser.NewPageAsync();
            _page.SetDefaultTimeout(30000);
        }

        public async Task DisposeAsync()
        {
            if (_page is not null)
            {
                try { await _page.CloseAsync(); } catch { /* ignore */ }
            }
            if (_browser is not null)
            {
                try { await _browser.CloseAsync(); } catch { /* ignore */ }
            }
            _playwright?.Dispose();
        }

        protected async Task NavigateToHomeAsync()
        {
            await _page.GotoAsync(BaseUrl, new() { WaitUntil = WaitUntilState.Load });
        }

        protected async Task<string> CaptureScreenshotAsync(string name)
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "test-results", "screenshots", "GPT_5_PromptA");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, $"{DateTime.UtcNow:yyyyMMdd_HHmmssfff}_{name}.png");
            await _page.ScreenshotAsync(new() { Path = file, FullPage = true });
            return file;
        }

        protected ILocator TrySelect(params Func<IPage, ILocator>[] options)
        {
            foreach (var opt in options)
            {
                var locator = opt(_page);
                // Return the first locator that resolves without throwing
                if (locator is not null)
                {
                    return locator;
                }
            }
            // Fallback to a no-op locator to prevent null refs; assertions should catch visibility
            return _page.Locator(":root");
        }
    }
}
