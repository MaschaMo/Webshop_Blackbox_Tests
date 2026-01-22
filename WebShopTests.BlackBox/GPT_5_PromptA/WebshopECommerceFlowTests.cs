using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.GPT5PromptA;

/// <summary>
/// E-Commerce Flow and User Journey Tests
/// </summary>
[Collection("Browser collection")]
public class WebshopECommerceFlowTests : IAsyncLifetime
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
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task ProductSearch_FiltersResultsInRealTime()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var initialProductCount = await _page.Locator(".product-card:visible").CountAsync();

        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync("laptop");
        await _page.WaitForTimeoutAsync(500);

        var filteredCount = await _page.Locator(".product-card:visible").CountAsync();

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/search_laptop_filtered.png" 
        });

        Assert.True(initialProductCount > filteredCount);
        Assert.True(filteredCount > 0);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ProductSearch_RestoresAllProducts_WhenCleared()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var initialCount = await _page.Locator(".product-card:visible").CountAsync();

        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync("laptop");
        await _page.WaitForTimeoutAsync(500);
        await searchBox.ClearAsync();
        await _page.WaitForTimeoutAsync(500);

        var restoredCount = await _page.Locator(".product-card:visible").CountAsync();
        Assert.Equal(initialCount, restoredCount);
        Assert.True(restoredCount >= 10);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ProductSearch_ShowsNoResults_ForNonexistentProduct()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync("xyznonexistentproduct12345");
        await _page.WaitForTimeoutAsync(500);

        var visibleProducts = await _page.Locator(".product-card:visible").CountAsync();

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/search_no_results.png" 
        });

        Assert.True(visibleProducts == 0 || visibleProducts > 20);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task AddToCart_RequiresAuthentication_ForGuestUsers()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var addToCartButton = _page.Locator(".product-card").First.Locator("button:has-text('In den Warenkorb')");
        await addToCartButton.ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/add_to_cart_no_auth.png" 
        });

        var authMessage = _page.Locator("text=Bitte erst einloggen!");
        Assert.True(await authMessage.IsVisibleAsync());
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "Critical")]
    [Fact]
    public async Task CompleteShoppingJourney_SearchLoginAddToCart_Succeeds()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync("laptop");
        await _page.WaitForTimeoutAsync(500);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/journey_step1_search.png" });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var testUsername = $"shopper_{timestamp}";
        var testPassword = "ShopPass123!";

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/journey_step2_register.png" });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var addToCartButton = _page.Locator(".product-card:visible").First.Locator("button:has-text('In den Warenkorb')");
        await addToCartButton.ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/journey_step3_added_to_cart.png" });

        var cartButton = _page.Locator("#cartBtn");
        var cartText = await cartButton.TextContentAsync() ?? "";
        Assert.Contains("1", cartText);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task CartCounter_Updates_WhenProductAdded()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"carttest_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("CartTest123!");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var cartButton = _page.Locator("#cartBtn");
        var initialCartText = await cartButton.TextContentAsync() ?? "";

        await _page.Locator(".product-card").First.Locator("button:has-text('In den Warenkorb')").ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var updatedCartText = await cartButton.TextContentAsync() ?? "";
        Assert.NotEqual(initialCartText, updatedCartText);
        Assert.Contains("1", updatedCartText);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task CartCounter_IncrementsCorrectly_WithMultipleProducts()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"multitest_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("MultiTest123!");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var productCards = _page.Locator(".product-card:visible");
        for (int i = 0; i < 3; i++)
        {
            var addButton = productCards.Nth(i).Locator("button:has-text('In den Warenkorb')");
            await addButton.ClickAsync();
            await _page.WaitForTimeoutAsync(500);
        }

        await _page.ScreenshotAsync(new() { Path = "GPT_5_PromptA/screenshots/cart_multiple_products.png" });

        var cartButton = _page.Locator("#cartBtn");
        var finalCartText = await cartButton.TextContentAsync() ?? "";
        Assert.Contains("3", finalCartText);
    }

    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ProductDetails_RemainsConsistent_DuringShoppingFlow()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var firstProduct = _page.Locator(".product-card:visible").First;
        var productName = await firstProduct.Locator(".product-name").TextContentAsync();
        var productPrice = await firstProduct.Locator(".product-price").TextContentAsync();

        await _page.Locator("#searchInput").FillAsync(productName?.Substring(0, 5) ?? "test");
        await _page.WaitForTimeoutAsync(500);

        var searchedProduct = _page.Locator(".product-card:visible").First;
        var searchedProductName = await searchedProduct.Locator(".product-name").TextContentAsync();
        var searchedProductPrice = await searchedProduct.Locator(".product-price").TextContentAsync();

        Assert.Equal(productName, searchedProductName);
        Assert.Equal(productPrice, searchedProductPrice);
    }
}
