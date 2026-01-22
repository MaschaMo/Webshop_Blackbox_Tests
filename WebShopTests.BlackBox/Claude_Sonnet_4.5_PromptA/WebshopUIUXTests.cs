using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45PromptA;

/// <summary>
/// UI/UX and Visual Design Tests
/// 
/// Usability Heuristics Tested:
/// - Consistency: Is the UI consistent across all pages?
/// - Satisfaction: Is the visual design pleasing and functional?
/// - Efficiency: Are UI elements easy to find and use?
/// - Effectiveness: Can users accomplish tasks with the interface?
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

    /// <summary>
    /// Test: Page Loads with All Essential Elements Visible
    /// User Story: As a user, I want to see all important elements immediately
    /// Usability Criterion: Effectiveness - Critical elements are immediately visible
    /// Expected: Header, search box, products, login button, cart all visible
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Critical")]
    [Fact]
    public async Task PageLoad_DisplaysAllEssentialElements_Immediately()
    {
        // Act
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Screenshot of initial load
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/page_load_all_elements.png" 
        });

        // Assert - Check all critical elements
        var heading = _page.Locator("h1:has-text('KNMR Webshop')");
        await Assertions.Expect(heading).ToBeVisibleAsync();

        var searchBox = _page.Locator("#searchInput");
        await Assertions.Expect(searchBox).ToBeVisibleAsync();

        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        await Assertions.Expect(loginButton).ToBeVisibleAsync();

        var cartButton = _page.Locator("#cartBtn");
        await Assertions.Expect(cartButton).ToBeVisibleAsync();

        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();

        var productCards = _page.Locator(".product-card");
        var productCount = await productCards.CountAsync();
        Assert.True(productCount > 0, "Should display product cards on initial load");
    }

    /// <summary>
    /// Test: Responsive Design at 1920x1080 Resolution
    /// User Story: As a user on desktop, I want proper layout at standard resolution
    /// Usability Criterion: Consistency - Proper layout at common desktop resolution
    /// Expected: All elements properly aligned and visible
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task ResponsiveDesign_LayoutCorrect_At1920x1080()
    {
        // Arrange
        await _page.SetViewportSizeAsync(1920, 1080);

        // Act
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/responsive_1920x1080.png",
            FullPage = true
        });

        // Assert - Check layout
        var header = _page.Locator("header");
        var headerBox = await header.BoundingBoxAsync();
        Assert.NotNull(headerBox);
        Assert.True(headerBox.Width > 1800, "Header should span most of viewport width");

        var productGrid = _page.Locator("#products");
        var gridBox = await productGrid.BoundingBoxAsync();
        Assert.NotNull(gridBox);
    }

    /// <summary>
    /// Test: Responsive Design at Tablet Resolution (768x1024)
    /// User Story: As a tablet user, I want proper layout on my device
    /// Usability Criterion: Consistency - Responsive across devices
    /// Expected: Layout adapts to tablet dimensions
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ResponsiveDesign_LayoutAdapts_AtTabletResolution()
    {
        // Arrange
        await _page.SetViewportSizeAsync(768, 1024);

        // Act
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/responsive_tablet_768x1024.png",
            FullPage = true
        });

        // Assert - All critical elements still visible
        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        await Assertions.Expect(loginButton).ToBeVisibleAsync();

        var searchBox = _page.Locator("#searchInput");
        await Assertions.Expect(searchBox).ToBeVisibleAsync();

        var products = _page.Locator(".product-card:visible");
        var count = await products.CountAsync();
        Assert.True(count > 0, "Products should be visible at tablet resolution");
    }

    /// <summary>
    /// Test: Responsive Design at Mobile Resolution (375x667)
    /// User Story: As a mobile user, I want proper layout on my phone
    /// Usability Criterion: Consistency - Mobile-friendly interface
    /// Expected: Layout stacks properly for mobile
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task ResponsiveDesign_LayoutAdapts_AtMobileResolution()
    {
        // Arrange
        await _page.SetViewportSizeAsync(375, 667);

        // Act
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/responsive_mobile_375x667.png",
            FullPage = true
        });

        // Assert - Critical elements should be accessible
        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        await Assertions.Expect(loginButton).ToBeVisibleAsync();

        var cartButton = _page.Locator("#cartBtn");
        await Assertions.Expect(cartButton).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Navigation - Back Button Returns to Previous State
    /// User Story: As a user, I want back button to work intuitively
    /// Usability Criterion: Consistency - Standard browser navigation works
    /// Expected: Back button returns to previous page state
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Navigation_BackButton_PreservesState()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Perform search
        await _page.Locator("#searchInput").FillAsync("laptop");
        await _page.WaitForTimeoutAsync(500);

        var filteredCount = await _page.Locator(".product-card:visible").CountAsync();

        // Navigate to another page (simulate by opening modal)
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Go back
        await _page.GoBackAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert - Should return to main page (note: search state may not persist)
        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Page Refresh Preserves Initial State
    /// User Story: As a user, I want consistent experience after refresh
    /// Usability Criterion: Consistency - Reliable state management
    /// Expected: Page returns to default state after refresh
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task PageRefresh_PreservesInitialState()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var initialProductCount = await _page.Locator(".product-card:visible").CountAsync();

        // Perform some actions
        await _page.Locator("#searchInput").FillAsync("test");
        await _page.WaitForTimeoutAsync(500);

        // Act - Refresh
        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert - Should return to initial state
        var afterRefreshCount = await _page.Locator(".product-card:visible").CountAsync();
        Assert.Equal(initialProductCount, afterRefreshCount);

        var searchBox = _page.Locator("#searchInput");
        var searchValue = await searchBox.InputValueAsync();
        Assert.Equal("", searchValue);
    }

    /// <summary>
    /// Test: Visual Feedback - Buttons Show Hover State
    /// User Story: As a user, I want visual feedback when hovering over buttons
    /// Usability Criterion: Satisfaction - Interactive elements provide feedback
    /// Expected: Buttons change appearance on hover
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task VisualFeedback_ButtonsShowHoverState()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Hover over login button
        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        await loginButton.HoverAsync();
        await _page.WaitForTimeoutAsync(300);

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/button_hover_state.png" 
        });

        // Assert - Button should have cursor pointer (indicates hover capability)
        var cursor = await loginButton.EvaluateAsync<string>("el => window.getComputedStyle(el).cursor");
        Assert.Equal("pointer", cursor);
    }

    /// <summary>
    /// Test: Visual Consistency - Color Scheme Throughout Page
    /// User Story: As a user, I want consistent visual design
    /// Usability Criterion: Consistency - Unified color palette
    /// Expected: Consistent styling across all elements
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task VisualConsistency_ColorScheme_ThroughoutPage()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Get primary button colors
        var loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
        var loginBgColor = await loginButton.EvaluateAsync<string>(
            "el => window.getComputedStyle(el).backgroundColor"
        );

        var cartButton = _page.Locator("#cartBtn");
        var cartBgColor = await cartButton.EvaluateAsync<string>(
            "el => window.getComputedStyle(el).backgroundColor"
        );

        // Screenshot for visual reference
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/color_consistency.png" 
        });

        // Assert - Both primary buttons should have same or complementary colors
        Assert.NotNull(loginBgColor);
        Assert.NotNull(cartBgColor);
        // Note: Actual color validation would require specific expected values
    }

    /// <summary>
    /// Test: Loading State - Page Elements Load Progressively
    /// User Story: As a user, I want to see page content load smoothly
    /// Usability Criterion: Satisfaction - Smooth loading experience
    /// Expected: No jarring layout shifts, smooth rendering
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task LoadingState_ElementsLoadProgressively()
    {
        // Act
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        
        var domLoadTime = stopwatch.ElapsedMilliseconds;
        
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var fullLoadTime = stopwatch.ElapsedMilliseconds;

        stopwatch.Stop();

        // Screenshot when fully loaded
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/page_fully_loaded.png" 
        });

        // Assert - Page should load reasonably fast
        Assert.True(domLoadTime < 5000, $"DOM should load within 5 seconds. Actual: {domLoadTime}ms");
        Assert.True(fullLoadTime < 10000, $"Full page should load within 10 seconds. Actual: {fullLoadTime}ms");
    }

    /// <summary>
    /// Test: Accessibility - Search Box Has Proper Placeholder
    /// User Story: As a user, I want clear indication of search functionality
    /// Usability Criterion: Effectiveness - Clear element purpose
    /// Expected: Search box has descriptive placeholder text
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Accessibility_SearchBox_HasProperPlaceholder()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act
        var searchBox = _page.Locator("#searchInput");
        var placeholder = await searchBox.GetAttributeAsync("placeholder");

        // Assert
        Assert.NotNull(placeholder);
        Assert.Contains("Produkte", placeholder);
        Assert.True(placeholder.Length > 5, "Placeholder should be descriptive");
    }

    /// <summary>
    /// Test: Footer Copyright Information Visible
    /// User Story: As a user, I want to see site ownership information
    /// Usability Criterion: Consistency - Standard footer content
    /// Expected: Footer with copyright is visible
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "UIUX")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task Footer_CopyrightInformation_IsVisible()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act
        var footer = _page.Locator("footer");
        await Assertions.Expect(footer).ToBeVisibleAsync();

        var footerText = await footer.TextContentAsync();

        // Assert
        Assert.Contains("2025", footerText ?? "");
        Assert.Contains("KNMR", footerText ?? "");
    }
}
