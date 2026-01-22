using Microsoft.Playwright;
using Xunit;
using System.Diagnostics;

namespace WebShopTests.BlackBox.ClaudeSonnet45PromptA;

/// <summary>
/// Performance and Timing Tests
/// 
/// Usability Heuristics Tested:
/// - Efficiency: How fast are key operations?
/// - Satisfaction: Is the application responsive enough?
/// - Effectiveness: Does performance enable task completion?
/// 
/// Metrics Captured:
/// - Page load times
/// - Time to interactive
/// - Search response time
/// - Action feedback latency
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

    /// <summary>
    /// Test: Initial Page Load Time
    /// User Story: As a user, I want the page to load quickly
    /// Usability Criterion: Efficiency - Fast initial load
    /// Expected: Page loads within acceptable time (< 3 seconds for DOM)
    /// Metric: Time to DOMContentLoaded and NetworkIdle
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Critical")]
    [Fact]
    public async Task PageLoad_CompletesWithin_AcceptableTime()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act
        await _page.GotoAsync(_baseUrl);
        var domLoadTime = stopwatch.ElapsedMilliseconds;
        
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var fullLoadTime = stopwatch.ElapsedMilliseconds;
        
        stopwatch.Stop();

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_page_load.png" 
        });

        // Assert
        Assert.True(domLoadTime < 3000, 
            $"DOM should load within 3 seconds. Actual: {domLoadTime}ms");
        Assert.True(fullLoadTime < 5000, 
            $"Full page should be ready within 5 seconds. Actual: {fullLoadTime}ms");

        // Log metrics for analysis
        Console.WriteLine($"[METRIC] DOM Load Time: {domLoadTime}ms");
        Console.WriteLine($"[METRIC] Full Load Time: {fullLoadTime}ms");
    }

    /// <summary>
    /// Test: Search Response Time
    /// User Story: As a user, I want instant search feedback
    /// Usability Criterion: Efficiency - Real-time search feels instant
    /// Expected: Search filters results within 500ms
    /// Metric: Time from input to results filtered
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Search_RespondsWithin_500Milliseconds()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var searchBox = _page.Locator("#searchInput");
        var stopwatch = Stopwatch.StartNew();

        // Act
        await searchBox.FillAsync("laptop");
        
        // Wait for search to filter
        await _page.WaitForTimeoutAsync(100);
        var filteredProducts = _page.Locator(".product-card:visible");
        await filteredProducts.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        
        stopwatch.Stop();
        var searchTime = stopwatch.ElapsedMilliseconds;

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_search_response.png" 
        });

        // Assert
        Assert.True(searchTime < 500, 
            $"Search should respond within 500ms. Actual: {searchTime}ms");

        Console.WriteLine($"[METRIC] Search Response Time: {searchTime}ms");
    }

    /// <summary>
    /// Test: Login Modal Opening Speed
    /// User Story: As a user, I want instant response when clicking login
    /// Usability Criterion: Satisfaction - Immediate UI feedback
    /// Expected: Modal appears within 300ms of click
    /// Metric: Time from button click to modal visible
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task LoginModal_OpensWithin_300Milliseconds()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        var stopwatch = Stopwatch.StartNew();

        // Act
        await loginButton.ClickAsync();
        
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        await loginHeading.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        
        stopwatch.Stop();
        var modalOpenTime = stopwatch.ElapsedMilliseconds;

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_modal_open.png" 
        });

        // Assert
        Assert.True(modalOpenTime < 300, 
            $"Modal should open within 300ms. Actual: {modalOpenTime}ms");

        Console.WriteLine($"[METRIC] Modal Open Time: {modalOpenTime}ms");
    }

    /// <summary>
    /// Test: Add to Cart Response Time (Authenticated)
    /// User Story: As a shopper, I want immediate feedback when adding to cart
    /// Usability Criterion: Satisfaction - Instant action confirmation
    /// Expected: Cart updates within 500ms
    /// Metric: Time from click to cart counter update
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task AddToCart_UpdatesWithin_500Milliseconds()
    {
        // Arrange - Register and login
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

        // Act
        await addButton.ClickAsync();
        
        // Wait for cart to update
        await _page.WaitForTimeoutAsync(100);
        await cartButton.Locator(":text('1')").WaitForAsync(new() { 
            State = WaitForSelectorState.Attached,
            Timeout = 1000
        });
        
        stopwatch.Stop();
        var cartUpdateTime = stopwatch.ElapsedMilliseconds;

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_cart_update.png" 
        });

        // Assert
        Assert.True(cartUpdateTime < 500, 
            $"Cart should update within 500ms. Actual: {cartUpdateTime}ms");

        Console.WriteLine($"[METRIC] Cart Update Time: {cartUpdateTime}ms");
    }

    /// <summary>
    /// Test: Multiple Search Operations Performance
    /// User Story: As a user, I want consistent search performance
    /// Usability Criterion: Efficiency - Consistent response times
    /// Expected: Average search time remains under 500ms across multiple operations
    /// Metric: Average and maximum search times over 5 searches
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task MultipleSearches_MaintainConsistent_Performance()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var searchBox = _page.Locator("#searchInput");
        var searchTerms = new[] { "laptop", "iphone", "monitor", "sony", "test" };
        var searchTimes = new List<long>();

        // Act - Perform multiple searches
        foreach (var term in searchTerms)
        {
            var stopwatch = Stopwatch.StartNew();
            
            await searchBox.FillAsync(term);
            await _page.WaitForTimeoutAsync(100);
            
            stopwatch.Stop();
            searchTimes.Add(stopwatch.ElapsedMilliseconds);
            
            await searchBox.ClearAsync();
            await _page.WaitForTimeoutAsync(100);
        }

        var averageSearchTime = searchTimes.Average();
        var maxSearchTime = searchTimes.Max();

        // Screenshot after tests
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_multiple_searches.png" 
        });

        // Assert
        Assert.True(averageSearchTime < 500, 
            $"Average search time should be under 500ms. Actual: {averageSearchTime:F2}ms");
        Assert.True(maxSearchTime < 1000, 
            $"Maximum search time should be under 1s. Actual: {maxSearchTime}ms");

        Console.WriteLine($"[METRIC] Average Search Time: {averageSearchTime:F2}ms");
        Console.WriteLine($"[METRIC] Max Search Time: {maxSearchTime}ms");
        Console.WriteLine($"[METRIC] Min Search Time: {searchTimes.Min()}ms");
    }

    /// <summary>
    /// Test: Product Rendering Performance
    /// User Story: As a user, I want products to render quickly
    /// Usability Criterion: Efficiency - Fast content display
    /// Expected: All products render within 2 seconds
    /// Metric: Time until all product cards are visible
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ProductCards_RenderWithin_2Seconds()
    {
        // Arrange
        var stopwatch = Stopwatch.StartNew();

        // Act
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        
        // Wait for product cards to be rendered
        var productCards = _page.Locator(".product-card");
        await productCards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        
        // Count visible products
        var productCount = await productCards.CountAsync();
        
        stopwatch.Stop();
        var renderTime = stopwatch.ElapsedMilliseconds;

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_product_render.png" 
        });

        // Assert
        Assert.True(renderTime < 2000, 
            $"Products should render within 2 seconds. Actual: {renderTime}ms");
        Assert.True(productCount > 0, "Products should be rendered");

        Console.WriteLine($"[METRIC] Product Render Time: {renderTime}ms");
        Console.WriteLine($"[METRIC] Product Count: {productCount}");
    }

    /// <summary>
    /// Test: Authentication Flow Performance
    /// User Story: As a user, I want fast registration/login
    /// Usability Criterion: Efficiency - Quick authentication
    /// Expected: Registration completes within 2 seconds
    /// Metric: Time from submit to authenticated state
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_CompletesWithin_2Seconds()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"speedtest_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("SpeedTest123!");

        var stopwatch = Stopwatch.StartNew();

        // Act
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        
        // Wait for modal to close (indicates success)
        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await productsHeading.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        
        stopwatch.Stop();
        var registrationTime = stopwatch.ElapsedMilliseconds;

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_registration.png" 
        });

        // Assert
        Assert.True(registrationTime < 2000, 
            $"Registration should complete within 2 seconds. Actual: {registrationTime}ms");

        Console.WriteLine($"[METRIC] Registration Time: {registrationTime}ms");
    }

    /// <summary>
    /// Test: Page Responsiveness Under Load
    /// User Story: As a user, I want consistent performance during active use
    /// Usability Criterion: Efficiency - Stable performance
    /// Expected: Page remains responsive during multiple rapid actions
    /// Metric: Total time for 10 rapid search operations
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Performance")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task PageResponsiveness_RemainsStable_UnderLoad()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var searchBox = _page.Locator("#searchInput");
        var stopwatch = Stopwatch.StartNew();

        // Act - Perform 10 rapid searches
        for (int i = 0; i < 10; i++)
        {
            await searchBox.FillAsync($"search{i}");
            await _page.WaitForTimeoutAsync(50);
        }

        stopwatch.Stop();
        var totalTime = stopwatch.ElapsedMilliseconds;

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/performance_under_load.png" 
        });

        // Assert - Should complete all operations reasonably fast
        Assert.True(totalTime < 5000, 
            $"10 rapid searches should complete within 5 seconds. Actual: {totalTime}ms");

        Console.WriteLine($"[METRIC] 10 Rapid Searches Total Time: {totalTime}ms");
        Console.WriteLine($"[METRIC] Average Per Search: {totalTime / 10.0:F2}ms");
    }
}
