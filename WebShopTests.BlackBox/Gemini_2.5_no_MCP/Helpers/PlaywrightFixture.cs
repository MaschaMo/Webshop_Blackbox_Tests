using Microsoft.Playwright;
using System;
using System.IO;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.Helpers
{
    /// <summary>
    /// Manages Playwright setup and teardown for tests.
    /// This fixture ensures that a Playwright instance, a browser, and a page are available for tests.
    /// It also handles trace and screenshot capture on test failure.
    /// </summary>
    public class PlaywrightFixture : IAsyncLifetime
    {
        public IPlaywright? Playwright { get; private set; }
        public IBrowser? Browser { get; private set; }
        public IPage? Page { get; private set; }
        public IBrowserContext? Context { get; private set; }

        private readonly string _tracePath;

        public PlaywrightFixture()
        {
            _tracePath = Path.Combine(Path.GetTempPath(), "playwright-traces");
            if (!Directory.Exists(_tracePath))
            {
                Directory.CreateDirectory(_tracePath);
            }
        }

        public async Task InitializeAsync()
        {
            // Install Playwright browsers if not already present
            Program.Main(new[] { "install" });

            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true // Set to false to watch tests run
            });
            Context = await Browser.NewContextAsync();
            await Context.Tracing.StartAsync(new()
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
            Page = await Context.NewPageAsync();
        }

        public async Task DisposeAsync()
        {
            if (Context != null)
            {
                // Stop tracing and save the trace file
                var traceFileName = $"trace-{Guid.NewGuid()}.zip";
                var traceFilePath = Path.Combine(_tracePath, traceFileName);
                await Context.Tracing.StopAsync(new()
                {
                    Path = traceFilePath
                });
                Console.WriteLine($"Trace saved to: {traceFilePath}");
            }

            if (Browser != null)
            {
                await Browser.CloseAsync();
            }

            Playwright?.Dispose();
        }

        public async Task TakeScreenshotOnFailure(string testName)
        {
            if (Page != null)
            {
                var screenshotPath = Path.Combine(Directory.GetCurrentDirectory(), "test-failures");
                if (!Directory.Exists(screenshotPath))
                {
                    Directory.CreateDirectory(screenshotPath);
                }
                var screenshotFile = Path.Combine(screenshotPath, $"{testName}-{DateTime.Now:yyyyMMdd_HHmmss}.png");
                await Page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotFile });
                Console.WriteLine($"Screenshot saved to: {screenshotFile}");
            }
        }
    }
}
