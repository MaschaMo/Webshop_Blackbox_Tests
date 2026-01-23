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
            await DismissOverlaysAsync();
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
                if (locator is not null)
                {
                    return locator;
                }
            }
            return _page.Locator(":root");
        }

        protected async Task<ILocator> SelectAsync(params Func<IPage, ILocator>[] options)
        {
            ILocator? last = null;
            foreach (var opt in options)
            {
                var locator = opt(_page);
                last = locator;
                try
                {
                    // Prefer first visible match
                    if (await locator.First.IsVisibleAsync())
                    {
                        return locator.First;
                    }
                    // Or any match at all
                    if (await locator.CountAsync() > 0)
                    {
                        return locator.First;
                    }
                }
                catch
                {
                    // ignore and continue trying other options
                }
            }
            return last ?? _page.Locator(":root");
        }

        protected async Task EnsureVisibleAsync(ILocator locator)
        {
            try
            {
                await locator.ScrollIntoViewIfNeededAsync();
                // Try to wait for visibility briefly; tolerate failure
                await Assertions.Expect(locator).ToBeVisibleAsync(new() { Timeout = 2000 });
            }
            catch { /* tolerate and allow fallback click */ }
        }

        protected async Task ClickSmartAsync(ILocator locator)
        {
            try
            {
                await EnsureVisibleAsync(locator);
                await locator.ClickAsync();
            }
            catch (Exception)
            {
                try
                {
                    await locator.ClickAsync(new() { Force = true });
                }
                catch
                {
                    // Last resort: DOM click via JS (bypasses actionability entirely)
                    try { await locator.EvaluateAsync("el => el.click()"); }
                    catch { throw; }
                }
            }
        }

        protected async Task DismissOverlaysAsync()
        {
            async Task TryClickAsync(Func<IPage, ILocator> sel)
            {
                try
                {
                    var loc = sel(_page);
                    if (await loc.IsVisibleAsync())
                    {
                        await loc.ClickAsync(new() { Force = true });
                        await _page.WaitForTimeoutAsync(150);
                    }
                }
                catch { }
            }

            // Cookie banners / consent dialogs / general popups (common German/English labels)
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Akzeptieren" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Alle akzeptieren" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Ich stimme zu" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Verstanden" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "OK" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Schließen" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Accept" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "I agree" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Got it" }));
            await TryClickAsync(p => p.GetByRole(AriaRole.Button, new() { Name = "Close" }));

            // Generic close icons in overlays
            await TryClickAsync(p => p.Locator("button[aria-label='Schließen'], button[aria-label='Close']"));
            await TryClickAsync(p => p.Locator(".cookie-accept, #cookie-accept, [id*='cookie'] button, [class*='cookie'] button"));
        }
    }
}
