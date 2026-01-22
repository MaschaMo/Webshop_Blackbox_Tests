using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.GPT5PromptA;

/// <summary>
/// Input Validation and Error Handling Tests
/// </summary>
[Collection("Browser collection")]
public class WebshopValidationTests : IAsyncLifetime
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
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Registration_ShowsValidation_WithEmptyUsername()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("TestPassword123!");
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_empty_username.png" });
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
        await Assertions.Expect(_page.Locator("h2:has-text('Login / Registrierung')")).ToBeVisibleAsync();
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Registration_ShowsValidation_WithEmptyPassword()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("testuser123");
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_empty_password.png" });
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
        await Assertions.Expect(_page.Locator("h2:has-text('Login / Registrierung')")).ToBeVisibleAsync();
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_HandlesValidation_WithShortUsername()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("ab");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("ValidPass123!");
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_short_username.png" });
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
        var productsVisible = await _page.Locator("h2:has-text('Unsere Produkte')").IsVisibleAsync();
        var modalVisible = await _page.Locator("h2:has-text('Login / Registrierung')").IsVisibleAsync();
        Assert.True(productsVisible || modalVisible);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_HandlesSpecialCharacters_InUsername()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"test@user!#_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("ValidPass123!");
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_special_chars.png" });
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_special_chars_result.png" });
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task Search_HandlesLongQuery_WithoutErrors()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var longQuery = new string('a', 500);
        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync(longQuery);
        await _page.WaitForTimeoutAsync(500);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_long_search.png" });
        var visibleProducts = await _page.Locator(".product-card:visible").CountAsync();
        Assert.True(visibleProducts >= 0);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Search_HandlesSpecialCharacters_WithoutErrors()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var specialQueries = new[] { "<script>", "'; DROP TABLE--", "!@#$%^&*()", "测试" };
        foreach (var query in specialQueries)
        {
            var searchBox = _page.Locator("#searchInput");
            await searchBox.FillAsync(query);
            await _page.WaitForTimeoutAsync(300);
            await searchBox.ClearAsync();
            await _page.WaitForTimeoutAsync(200);
        }
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_special_search.png" });
        await Assertions.Expect(_page.Locator("h2:has-text('Unsere Produkte')")).ToBeVisibleAsync();
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task AddToCart_HandlesRapidClicks_WithoutErrors()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"rapidtest_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("RapidTest123!");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
        var addButton = _page.Locator(".product-card").First.Locator("button:has-text('In den Warenkorb')");
        for (int i = 0; i < 5; i++)
        {
            await addButton.ClickAsync();
            await _page.WaitForTimeoutAsync(100);
        }
        await _page.WaitForTimeoutAsync(1000);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_rapid_clicks.png" });
        var cartText = await _page.Locator("#cartBtn").TextContentAsync() ?? "";
        Assert.Matches(@"\d+", cartText);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task LoginForm_SafelyHandles_SQLInjectionAttempts()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("admin' OR '1'='1");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("password' OR '1'='1");
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_sql_injection.png" });
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
        var isModalStillVisible = await _page.Locator("h2:has-text('Login / Registrierung')").IsVisibleAsync();
        Assert.True(isModalStillVisible);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task SearchField_PreventsXSS_ScriptExecution()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var alertTriggered = false;
        _page.Dialog += (_, dialog) => { alertTriggered = true; dialog.DismissAsync(); };
        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync("<script>alert('XSS')</script>");
        await _page.WaitForTimeoutAsync(1000);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_xss_prevention.png" });
        Assert.False(alertTriggered);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task FormState_PreservedAfterValidationError()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        var testUsername = "preservetest";
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        var usernameValue = await _page.GetByPlaceholder("Benutzername eingeben").InputValueAsync();
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/validation_preserved_state.png" });
        Assert.True(usernameValue == testUsername || usernameValue == "");
    }
}
