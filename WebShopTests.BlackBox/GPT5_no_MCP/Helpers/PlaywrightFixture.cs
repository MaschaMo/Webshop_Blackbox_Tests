using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.GPT5NoMCP.Helpers;

public class PlaywrightFixture : IAsyncLifetime
{
    public IPlaywright? Playwright { get; private set; }
    public IBrowser? Browser { get; private set; }

    public async Task InitializeAsync()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
            SlowMo = 0
        });
    }

    public async Task DisposeAsync()
    {
        if (Browser != null)
        {
            await Browser.CloseAsync();
        }
        Playwright?.Dispose();
    }

    public async Task<IPage> NewPageAsync(int? width = null, int? height = null)
    {
        if (Browser == null) throw new InvalidOperationException("Browser not initialized");

        var context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = (width.HasValue && height.HasValue) ? new ViewportSize { Width = width.Value, Height = height.Value } : null,
            IgnoreHTTPSErrors = true,
            BypassCSP = true,
        });

        var page = await context.NewPageAsync();
        AttachConsoleLogger(page);
        return page;
    }

    private static void AttachConsoleLogger(IPage page)
    {
        page.Console += (_, msg) =>
        {
            System.Diagnostics.Debug.WriteLine($"[console:{msg.Type}] {msg.Text}");
        };
    }
}
