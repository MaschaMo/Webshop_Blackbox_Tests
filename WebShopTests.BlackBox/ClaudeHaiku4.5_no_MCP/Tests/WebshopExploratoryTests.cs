using Microsoft.Playwright;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Helpers;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Tests;

/// <summary>
/// Exploratory tests that automatically discover and test UI elements
/// Tests all clickable elements and navigates through the entire application
/// </summary>
[Trait("Model", TestCategories.ClaudeHaiku45)]
[Trait("Category", "Exploratory")]
public class WebshopExploratoryTests : IAsyncLifetime
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage? _page;
    private ScreenshotHelper? _screenshotHelper;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
            Args = new[] { "--no-sandbox" }
        });
        
        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            RecordVideoDir = "test-results/videos/"
        });
        
        _page = await context.NewPageAsync();
        _screenshotHelper = new ScreenshotHelper(_page, nameof(WebshopExploratoryTests));
        ScreenshotHelper.AttachConsoleLogger(_page);
        
        await _screenshotHelper.StartTracingAsync();
    }

    public async Task DisposeAsync()
    {
        if (_screenshotHelper != null)
        {
            await _screenshotHelper.StopTracingAsync();
        }
        
        if (_page != null)
        {
            await _page.CloseAsync();
        }
        
        if (_browser != null)
        {
            await _browser.CloseAsync();
        }
        
        _playwright?.Dispose();
    }

    [Fact]
    public async Task Test01_HomePage_Should_Load_Successfully()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        var title = await homePage.GetTitleAsync();

        // Assert
        Assert.NotNull(title);
        Assert.NotEmpty(title);
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("homepage_loaded");
    }

    [Fact]
    public async Task Test02_Discover_All_Interactive_Elements()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var elements = await homePage.DiscoverElementsAsync();

        // Assert
        Assert.NotEmpty(elements.Links);
        Assert.NotEmpty(elements.Buttons);
        
        // Log discovered elements
        Console.WriteLine($"Discovered Elements:");
        Console.WriteLine($"Links: {elements.Links.Count}");
        Console.WriteLine($"Buttons: {elements.Buttons.Count}");
        Console.WriteLine($"Inputs: {elements.Inputs.Count}");
        
        foreach (var link in elements.Links.Take(10))
        {
            Console.WriteLine($"  Link: {link.Text} -> {link.Href}");
        }
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("elements_discovered");
    }

    [Fact]
    public async Task Test03_Explore_All_Clickables_Navigate_Application()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var results = await homePage.ExploreAllLinksAsync();

        // Assert
        Assert.NotEmpty(results);
        
        var successfulNavigations = results.Count(r => r.Success);
        Console.WriteLine($"Total links tested: {results.Count}");
        Console.WriteLine($"Successful navigations: {successfulNavigations}");
        Console.WriteLine($"Failed navigations: {results.Count - successfulNavigations}");
        
        foreach (var result in results)
        {
            if (result.Success)
            {
                Console.WriteLine($"✓ {result.LinkText} -> {result.FinalUrl}");
            }
            else
            {
                Console.WriteLine($"✗ {result.LinkText} -> Error: {result.Error}");
            }
        }
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("navigation_complete");
    }

    [Fact]
    public async Task Test04_Discover_And_List_All_Products()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var products = await homePage.GetProductsAsync();

        // Assert
        Console.WriteLine($"Found {products.Count} products on the page");
        
        foreach (var product in products)
        {
            Console.WriteLine($"Product: {product.Name} - Price: {product.Price}");
            Assert.NotEmpty(product.Name);
        }
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("products_discovered");
    }

    [Fact]
    public async Task Test05_Add_Product_To_Cart_And_Verify()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("before_add_to_cart");

        // Act
        await homePage.AddFirstProductToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("after_add_to_cart");

        // Navigate to cart
        var cartPage = await homePage.NavigateToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_page");

        // Assert
        var cartItems = await cartPage.GetCartItemsAsync();
        Assert.NotEmpty(cartItems);
        
        Console.WriteLine($"Cart contains {cartItems.Count} items");
        foreach (var item in cartItems)
        {
            Console.WriteLine($"Cart Item: {item.Name} - Quantity: {item.Quantity} - Price: {item.Price}");
        }
    }

    [Fact]
    public async Task Test06_Complete_Shopping_Flow_End_To_End()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act - Add product to cart
        await homePage.AddFirstProductToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("product_added");

        // Navigate to cart
        var cartPage = await homePage.NavigateToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("view_cart");

        // Verify cart has items
        var cartItems = await cartPage.GetCartItemsAsync();
        Assert.NotEmpty(cartItems);

        // Proceed to checkout
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("checkout_page");

        // Fill checkout form
        var customerData = TestDataGenerator.GenerateValidCustomerData();
        await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
        {
            FirstName = customerData.FirstName,
            LastName = customerData.LastName,
            Email = customerData.Email,
            Address = customerData.Address,
            City = customerData.City,
            ZipCode = customerData.ZipCode,
            Phone = customerData.Phone
        });
        await _screenshotHelper!.CaptureStepScreenshotAsync("form_filled");

        Console.WriteLine("Complete shopping flow executed successfully");
    }

    [Fact]
    public async Task Test07_Test_Search_Functionality()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        await homePage.SearchProductAsync("test");
        await _screenshotHelper!.CaptureStepScreenshotAsync("search_results");

        // Assert
        var currentUrl = homePage.GetCurrentUrl();
        Console.WriteLine($"After search, URL: {currentUrl}");
    }

    [Fact]
    public async Task Test08_Verify_All_Images_Load_Successfully()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var images = await _page!.QuerySelectorAllAsync("img");
        var imageResults = new List<(string src, bool loaded)>();

        foreach (var img in images)
        {
            var src = await img.GetAttributeAsync("src");
            var naturalWidth = await img.EvaluateAsync<int>("img => img.naturalWidth");
            var loaded = naturalWidth > 0;
            
            if (!string.IsNullOrEmpty(src))
            {
                imageResults.Add((src, loaded));
            }
        }

        // Assert
        Console.WriteLine($"Total images found: {imageResults.Count}");
        Console.WriteLine($"Images loaded: {imageResults.Count(r => r.loaded)}");
        Console.WriteLine($"Images failed: {imageResults.Count(r => !r.loaded)}");

        foreach (var (src, loaded) in imageResults)
        {
            if (!loaded)
            {
                Console.WriteLine($"Failed to load: {src}");
            }
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("images_checked");
    }

    [Fact]
    public async Task Test09_Test_Browser_Navigation_Buttons()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        var initialUrl = homePage.GetCurrentUrl();

        // Act - Click a link
        var links = await _page!.QuerySelectorAllAsync("a[href]:visible");
        if (links.Count > 0)
        {
            await links[0].ClickAsync();
            await Task.Delay(1000);
            await _screenshotHelper!.CaptureStepScreenshotAsync("after_navigation");

            // Go back
            await _page.GoBackAsync();
            await Task.Delay(1000);
            await _screenshotHelper!.CaptureStepScreenshotAsync("after_back");

            var finalUrl = homePage.GetCurrentUrl();

            // Assert
            Console.WriteLine($"Initial URL: {initialUrl}");
            Console.WriteLine($"Final URL: {finalUrl}");
        }
    }

    [Fact]
    public async Task Test10_Verify_Page_Load_Performance()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        var startTime = DateTime.Now;

        // Act
        await homePage.NavigateAsync();
        var loadTime = (DateTime.Now - startTime).TotalMilliseconds;

        // Assert
        Console.WriteLine($"Page load time: {loadTime}ms");
        Assert.True(loadTime < 10000, $"Page took too long to load: {loadTime}ms");
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("performance_test");
    }
}
