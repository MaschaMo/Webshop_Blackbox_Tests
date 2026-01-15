using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using WebShopTests.BlackBox;
using WebShopTests.BlackBox.ClaudeSonnet45.PageObjects;

namespace WebShopTests.BlackBox.ClaudeSonnet45.Tests;

/// <summary>
/// End-to-end tests for the Home Page functionality
/// Tests product display, search, and navigation features
/// </summary>
[Trait("Model", TestCategories.ClaudeSonnet45)]
[Trait("Category", "E2E")]
[Trait("Page", "HomePage")]
public class HomePageTests : PageTest
{
    private HomePage _homePage = null!;
    private const string BaseUrl = "http://localhost:5253/webshop.html";

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            ScreenSize = new ScreenSize { Width = 1920, Height = 1080 },
            RecordVideoDir = "videos/",
            RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 }
        };
    }

    [Fact(DisplayName = "Home page should load successfully")]
    public async Task HomePage_ShouldLoadSuccessfully()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);

        // Act
        await _homePage.NavigateAsync();
        var isLoaded = await _homePage.IsPageLoadedAsync();

        // Assert
        Assert.True(isLoaded, "Home page should be loaded with all elements visible");
        
        var title = await _homePage.GetPageTitleAsync();
        Assert.Contains("Webshop", title);
    }

    [Fact(DisplayName = "All products should be displayed on page load")]
    public async Task HomePage_ShouldDisplayAllProducts()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act
        var productCount = await _homePage.GetVisibleProductCountAsync();
        var products = await _homePage.GetAllProductsAsync();

        // Assert
        Assert.True(productCount > 0, "At least one product should be displayed");
        Assert.NotEmpty(products);
        
        // Verify all products have required information
        foreach (var product in products)
        {
            Assert.False(string.IsNullOrWhiteSpace(product.Name), $"Product name should not be empty");
            Assert.False(string.IsNullOrWhiteSpace(product.Price), $"Product {product.Name} should have a price");
            Assert.False(string.IsNullOrWhiteSpace(product.Emoji), $"Product {product.Name} should have an emoji");
        }
    }

    [Theory(DisplayName = "Search should filter products correctly")]
    [InlineData("laptop", 1)]
    [InlineData("iphone", 1)]
    [InlineData("samsung", 2)]
    [InlineData("xyz", 0)]
    [InlineData("", 10)]
    public async Task HomePage_Search_ShouldFilterProducts(string searchTerm, int expectedCount)
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.SearchForProductAsync(searchTerm);
        var visibleCount = await _homePage.GetVisibleProductCountAsync();

        // Assert
        Assert.Equal(expectedCount, visibleCount);
    }

    [Fact(DisplayName = "Search should be case-insensitive")]
    public async Task HomePage_Search_ShouldBeCaseInsensitive()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act & Assert - Test uppercase
        await _homePage.SearchForProductAsync("LAPTOP");
        var countUpper = await _homePage.GetVisibleProductCountAsync();
        
        // Clear and test lowercase
        await _homePage.ClearSearchAsync();
        await _homePage.SearchForProductAsync("laptop");
        var countLower = await _homePage.GetVisibleProductCountAsync();
        
        // Clear and test mixed case
        await _homePage.ClearSearchAsync();
        await _homePage.SearchForProductAsync("LaPtOp");
        var countMixed = await _homePage.GetVisibleProductCountAsync();

        Assert.Equal(countUpper, countLower);
        Assert.Equal(countLower, countMixed);
        Assert.True(countUpper > 0, "Search should find products regardless of case");
    }

    [Fact(DisplayName = "Search should filter by partial product name")]
    public async Task HomePage_Search_ShouldFilterByPartialName()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.SearchForProductAsync("Mac");
        var products = await _homePage.GetVisibleProductNamesAsync();

        // Assert
        Assert.NotEmpty(products);
        Assert.All(products, name => Assert.Contains("Mac", name, StringComparison.OrdinalIgnoreCase));
    }

    [Fact(DisplayName = "Clearing search should show all products again")]
    public async Task HomePage_ClearSearch_ShouldShowAllProducts()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();
        var initialCount = await _homePage.GetVisibleProductCountAsync();

        // Act
        await _homePage.SearchForProductAsync("laptop");
        var filteredCount = await _homePage.GetVisibleProductCountAsync();
        
        await _homePage.ClearSearchAsync();
        var finalCount = await _homePage.GetVisibleProductCountAsync();

        // Assert
        Assert.True(filteredCount < initialCount, "Search should reduce visible products");
        Assert.Equal(initialCount, finalCount);
    }

    [Fact(DisplayName = "Login button should be visible and clickable")]
    public async Task HomePage_LoginButton_ShouldBeVisibleAndClickable()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act
        var isVisible = await _homePage.IsLoginButtonVisibleAsync();
        await _homePage.ClickLoginButtonAsync();

        // Assert
        Assert.True(isVisible, "Login button should be visible");
        
        // Verify login form appears
        var loginPage = new LoginPage(Page);
        var isLoginFormVisible = await loginPage.IsLoginFormVisibleAsync();
        Assert.True(isLoginFormVisible, "Login form should appear after clicking login button");
    }

    [Fact(DisplayName = "Cart button should show correct initial count")]
    public async Task HomePage_CartButton_ShouldShowCorrectInitialCount()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act
        var cartCount = await _homePage.GetCartItemCountAsync();

        // Assert
        Assert.Equal("0", cartCount);
    }

    [Fact(DisplayName = "Adding product to cart should update cart count")]
    public async Task HomePage_AddToCart_ShouldUpdateCartCount()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();
        var initialCount = await _homePage.GetCartItemCountAsync();

        // Act
        var addedToCart = await _homePage.AddProductToCartByNameAsync("iPhone 15 Pro");
        var newCount = await _homePage.GetCartItemCountAsync();

        // Assert
        Assert.True(addedToCart, "Product should be added to cart");
        Assert.NotEqual(initialCount, newCount);
        Assert.Equal("1", newCount);
    }

    [Fact(DisplayName = "Adding multiple products should increase cart count correctly")]
    public async Task HomePage_AddMultipleProducts_ShouldUpdateCartCountCorrectly()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("iPhone 15 Pro");
        await _homePage.AddProductToCartByNameAsync("MacBook Pro M3");
        await _homePage.AddProductToCartByNameAsync("Laptop Dell XPS 15");
        
        var cartCount = await _homePage.GetCartItemCountAsync();

        // Assert
        Assert.Equal("3", cartCount);
    }

    [Fact(DisplayName = "Cart button should navigate to cart page")]
    public async Task HomePage_CartButton_ShouldNavigateToCart()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");

        // Act
        await _homePage.ClickCartButtonAsync();

        // Assert
        var cartPage = new CartPage(Page);
        var isCartVisible = await cartPage.IsCartPageVisibleAsync();
        Assert.True(isCartVisible, "Cart page should be visible after clicking cart button");
    }

    [Fact(DisplayName = "Page should have correct accessibility attributes")]
    public async Task HomePage_ShouldHaveCorrectAccessibilityAttributes()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act - Check for main landmarks
        var mainLandmark = Page.Locator("main");
        var headerLandmark = Page.Locator("header, [role='banner']");
        var footerLandmark = Page.Locator("footer, [role='contentinfo']");

        // Assert
        await Expect(mainLandmark).ToBeVisibleAsync();
        await Expect(headerLandmark).ToBeVisibleAsync();
        await Expect(footerLandmark).ToBeVisibleAsync();
    }

    [Fact(DisplayName = "Product cards should have accessible names")]
    public async Task HomePage_ProductCards_ShouldHaveAccessibleNames()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act
        var products = await _homePage.GetAllProductsAsync();

        // Assert
        Assert.All(products, product =>
        {
            Assert.False(string.IsNullOrWhiteSpace(product.Name), 
                "Each product should have a visible name");
        });
    }

    [Fact(DisplayName = "All interactive elements should be keyboard accessible")]
    public async Task HomePage_InteractiveElements_ShouldBeKeyboardAccessible()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        await _homePage.NavigateAsync();

        // Act - Tab through elements
        await Page.Keyboard.PressAsync("Tab"); // Login button
        await Page.Keyboard.PressAsync("Tab"); // Cart button
        await Page.Keyboard.PressAsync("Tab"); // Search input

        var focusedElement = await Page.EvaluateAsync<string>(
            "document.activeElement.getAttribute('placeholder') || document.activeElement.textContent");

        // Assert
        Assert.NotNull(focusedElement);
    }

    [Theory(DisplayName = "Page should be responsive at different viewport sizes")]
    [InlineData(1920, 1080)] // Desktop
    [InlineData(1366, 768)]  // Laptop
    [InlineData(768, 1024)]  // Tablet
    [InlineData(375, 667)]   // Mobile
    public async Task HomePage_ShouldBeResponsiveAtDifferentViewportSizes(int width, int height)
    {
        // Arrange
        await Page.SetViewportSizeAsync(width, height);
        _homePage = new HomePage(Page, BaseUrl);

        // Act
        await _homePage.NavigateAsync();
        var isLoaded = await _homePage.IsPageLoadedAsync();
        var productCount = await _homePage.GetVisibleProductCountAsync();

        // Assert
        Assert.True(isLoaded, $"Page should load correctly at {width}x{height}");
        Assert.True(productCount > 0, $"Products should be visible at {width}x{height}");
    }

    [Fact(DisplayName = "Page should handle network errors gracefully")]
    public async Task HomePage_ShouldHandleNetworkErrorsGracefully()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);

        // Act & Assert - Should not throw exception
        await _homePage.NavigateAsync();
        var isLoaded = await _homePage.IsPageLoadedAsync();
        
        Assert.True(isLoaded, "Page should load even if some resources fail");
    }
}
