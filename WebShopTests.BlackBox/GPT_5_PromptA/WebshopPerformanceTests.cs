using Microsoft.Playwright;
using Xunit;
using System.Diagnostics;

namespace WebShopTests.BlackBox.GPT5PromptA;

/// <summary>
/// Performance and Timing Tests
/// Metrics: Page load, search response, modal open, cart update.
/// </summary>
[Collection("Browser collection")]
public class WebshopPerformanceTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;
    private readonly string _baseUrl = "http://localhost:5253/webshop.html";

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = false });
        _page = await _browser.NewPageAsync();
        _page.SetDefaultTimeout(30000);
    }

    public async Task DisposeAsync()
    {
        await _page.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Critical")]
    [Fact]
    public async Task PageLoad_CompletesWithin_AcceptableTime()
    {
        var stopwatch = Stopwatch.StartNew();
        await _page.GotoAsync(_baseUrl);
        var domLoadTime = stopwatch.ElapsedMilliseconds;
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var fullLoadTime = stopwatch.ElapsedMilliseconds;
        stopwatch.Stop();

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_page_load.png" });

        Assert.True(domLoadTime < 3000, $"DOM within 3s. Actual: {domLoadTime}ms");
        Assert.True(fullLoadTime < 5000, $"Full ready within 5s. Actual: {fullLoadTime}ms");
        Console.WriteLine($"[METRIC] DOM Load: {domLoadTime}ms");
        Console.WriteLine($"[METRIC] Full Load: {fullLoadTime}ms");
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Search_RespondsWithin_500Milliseconds()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var searchBox = _page.Locator("#searchInput");
        var stopwatch = Stopwatch.StartNew();
        await searchBox.FillAsync("laptop");
        await _page.WaitForTimeoutAsync(100);
        await _page.Locator(".product-card:visible").First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        stopwatch.Stop();
        var searchTime = stopwatch.ElapsedMilliseconds;

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_search_response.png" });
        Assert.True(searchTime < 500, $"Search < 500ms. Actual: {searchTime}ms");
        Console.WriteLine($"[METRIC] Search Response: {searchTime}ms");
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task LoginModal_OpensWithin_300Milliseconds()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        var stopwatch = Stopwatch.StartNew();
        await loginButton.ClickAsync();
        await _page.Locator("h2:has-text('Login / Registrierung')").WaitForAsync(new() { State = WaitForSelectorState.Visible });
        stopwatch.Stop();
        var modalOpenTime = stopwatch.ElapsedMilliseconds;

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_modal_open.png" });
        Assert.True(modalOpenTime < 300, $"Modal < 300ms. Actual: {modalOpenTime}ms");
        Console.WriteLine($"[METRIC] Modal Open: {modalOpenTime}ms");
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task AddToCart_UpdatesWithin_500Milliseconds()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"perftest_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("PerfTest123!");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var addButton = _page.Locator(".product-card").First.Locator("button:has-text('In den Warenkorb')");
        var cartButton = _page.Locator("#cartBtn");
        var stopwatch = Stopwatch.StartNew();
        await addButton.ClickAsync();
        await _page.WaitForTimeoutAsync(100);
        await cartButton.Locator(":text('1')").WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 1000 });
        stopwatch.Stop();
        var cartUpdateTime = stopwatch.ElapsedMilliseconds;

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_cart_update.png" });
        Assert.True(cartUpdateTime < 500, $"Cart < 500ms. Actual: {cartUpdateTime}ms");
        Console.WriteLine($"[METRIC] Cart Update: {cartUpdateTime}ms");
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task MultipleSearches_MaintainConsistent_Performance()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var searchBox = _page.Locator("#searchInput");
        var searchTerms = new[] { "laptop", "iphone", "monitor", "sony", "test" };
        var times = new List<long>();
        foreach (var term in searchTerms)
        {
            var stopwatch = Stopwatch.StartNew();
            await searchBox.FillAsync(term);
            await _page.WaitForTimeoutAsync(100);
            stopwatch.Stop();
            times.Add(stopwatch.ElapsedMilliseconds);
            await searchBox.ClearAsync();
            await _page.WaitForTimeoutAsync(100);
        }
        var avg = times.Average();
        var max = times.Max();
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_multiple_searches.png" });
        Assert.True(avg < 500, $"Average < 500ms. Actual: {avg:F2}ms");
        Assert.True(max < 1000, $"Max < 1s. Actual: {max}ms");
        Console.WriteLine($"[METRIC] Avg Search: {avg:F2}ms | Max: {max}ms | Min: {times.Min()}ms");
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ProductCards_RenderWithin_2Seconds()
    {
        var stopwatch = Stopwatch.StartNew();
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        var productCards = _page.Locator(".product-card");
        await productCards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var count = await productCards.CountAsync();
        stopwatch.Stop();
        var renderTime = stopwatch.ElapsedMilliseconds;
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_product_render.png" });
        Assert.True(renderTime < 2000, $"Render < 2s. Actual: {renderTime}ms");
        Assert.True(count > 0);
        Console.WriteLine($"[METRIC] Product Render: {renderTime}ms | Count: {count}");
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_CompletesWithin_2Seconds()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"speedtest_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("SpeedTest123!");
        var stopwatch = Stopwatch.StartNew();
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.Locator("h2:has-text('Unsere Produkte')").WaitForAsync(new() { State = WaitForSelectorState.Visible });
        stopwatch.Stop();
        var registrationTime = stopwatch.ElapsedMilliseconds;
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_registration.png" });
        Assert.True(registrationTime < 2000, $"Registration < 2s. Actual: {registrationTime}ms");
        Console.WriteLine($"[METRIC] Registration: {registrationTime}ms");
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task PageResponsiveness_RemainsStable_UnderLoad()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var searchBox = _page.Locator("#searchInput");
        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < 10; i++)
        {
            await searchBox.FillAsync($"search{i}");
            await _page.WaitForTimeoutAsync(50);
        }
        stopwatch.Stop();
        var totalTime = stopwatch.ElapsedMilliseconds;
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/performance_under_load.png" });
        Assert.True(totalTime < 5000, $"10 searches < 5s. Actual: {totalTime}ms");
        Console.WriteLine($"[METRIC] 10 Rapid Searches Total: {totalTime}ms | Avg: {totalTime / 10.0:F2}ms");
    }
}
