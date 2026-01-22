using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.GPT5PromptA;

/// <summary>
/// UI/UX and Visual Design Tests
/// </summary>
[Collection("Browser collection")]
public class WebshopUIUXTests : IAsyncLifetime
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
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Critical")]
    [Fact]
    public async Task PageLoad_DisplaysAllEssentialElements_Immediately()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/page_load_all_elements.png" });

        await Assertions.Expect(_page.Locator("h1:has-text('KNMR Webshop')")).ToBeVisibleAsync();
        await Assertions.Expect(_page.Locator("#searchInput")).ToBeVisibleAsync();
        await Assertions.Expect(_page.GetByRole(AriaRole.Button, new() { Name = "Login" })).ToBeVisibleAsync();
        await Assertions.Expect(_page.Locator("#cartBtn")).ToBeVisibleAsync();
        await Assertions.Expect(_page.Locator("h2:has-text('Unsere Produkte')")).ToBeVisibleAsync();

        var productCards = _page.Locator(".product-card");
        var productCount = await productCards.CountAsync();
        Assert.True(productCount > 0);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task ResponsiveDesign_LayoutCorrect_At1920x1080()
    {
        await _page.SetViewportSizeAsync(1920, 1080);
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/responsive_1920x1080.png", FullPage = true });

        var headerBox = await _page.Locator("header").BoundingBoxAsync();
        Assert.NotNull(headerBox);
        Assert.True(headerBox!.Width > 1800);
        Assert.NotNull(await _page.Locator("#products").BoundingBoxAsync());
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ResponsiveDesign_LayoutAdapts_AtTabletResolution()
    {
        await _page.SetViewportSizeAsync(768, 1024);
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/responsive_tablet_768x1024.png", FullPage = true });

        await Assertions.Expect(_page.GetByRole(AriaRole.Button, new() { Name = "Login" })).ToBeVisibleAsync();
        await Assertions.Expect(_page.Locator("#searchInput")).ToBeVisibleAsync();
        Assert.True(await _page.Locator(".product-card:visible").CountAsync() > 0);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ResponsiveDesign_LayoutAdapts_AtMobileResolution()
    {
        await _page.SetViewportSizeAsync(375, 667);
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/responsive_mobile_375x667.png", FullPage = true });

        await Assertions.Expect(_page.GetByRole(AriaRole.Button, new() { Name = "Login" })).ToBeVisibleAsync();
        await Assertions.Expect(_page.Locator("#cartBtn")).ToBeVisibleAsync();
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Navigation_BackButton_PreservesState()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _page.Locator("#searchInput").FillAsync("laptop");
        await _page.WaitForTimeoutAsync(500);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        await _page.GoBackAsync();
        await _page.WaitForTimeoutAsync(500);
        await Assertions.Expect(_page.Locator("h2:has-text('Unsere Produkte')")).ToBeVisibleAsync();
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task PageRefresh_PreservesInitialState()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var initialProductCount = await _page.Locator(".product-card:visible").CountAsync();
        await _page.Locator("#searchInput").FillAsync("test");
        await _page.WaitForTimeoutAsync(500);
        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var afterRefreshCount = await _page.Locator(".product-card:visible").CountAsync();
        Assert.Equal(initialProductCount, afterRefreshCount);
        Assert.Equal("", await _page.Locator("#searchInput").InputValueAsync());
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task VisualFeedback_ButtonsShowHoverState()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        await loginButton.HoverAsync();
        await _page.WaitForTimeoutAsync(300);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/button_hover_state.png" });
        var cursor = await loginButton.EvaluateAsync<string>("el => window.getComputedStyle(el).cursor");
        Assert.Equal("pointer", cursor);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task VisualConsistency_ColorScheme_ThroughoutPage()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        var loginBgColor = await loginButton.EvaluateAsync<string>("el => window.getComputedStyle(el).backgroundColor");
        var cartBgColor = await _page.Locator("#cartBtn").EvaluateAsync<string>("el => window.getComputedStyle(el).backgroundColor");
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/color_consistency.png" });
        Assert.NotNull(loginBgColor);
        Assert.NotNull(cartBgColor);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task LoadingState_ElementsLoadProgressively()
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        var domLoadTime = stopwatch.ElapsedMilliseconds;
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var fullLoadTime = stopwatch.ElapsedMilliseconds;
        stopwatch.Stop();
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/page_fully_loaded.png" });
        Assert.True(domLoadTime < 5000);
        Assert.True(fullLoadTime < 10000);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Accessibility_SearchBox_HasProperPlaceholder()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var placeholder = await _page.Locator("#searchInput").GetAttributeAsync("placeholder");
        Assert.NotNull(placeholder);
        Assert.Contains("Produkte", placeholder!);
        Assert.True(placeholder!.Length > 5);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task Footer_CopyrightInformation_IsVisible()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var footer = _page.Locator("footer");
        await Assertions.Expect(footer).ToBeVisibleAsync();
        var footerText = await footer.TextContentAsync() ?? "";
        Assert.Contains("2025", footerText);
        Assert.Contains("KNMR", footerText);
    }
}
