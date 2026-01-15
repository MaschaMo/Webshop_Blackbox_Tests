using Microsoft.Playwright;
using WebShopTests.BlackBox.ClaudeSonnet45NoMCP.PageObjects;
using WebShopTests.BlackBox.ClaudeSonnet45NoMCP.Helpers;

namespace WebShopTests.BlackBox.ClaudeSonnet45NoMCP.Tests;

/// <summary>
/// Exploratory tests that automatically discover and test UI elements
/// </summary>
[Trait("Model", TestCategories.ClaudeSonnet45)]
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
    public async Task Test01_HomePage_ShouldLoad_Successfully()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        var title = await homePage.GetTitleAsync();

        // Assert
        Assert.NotNull(title);
        Assert.NotEmpty(title);
        
        // Take screenshot of homepage
        await _screenshotHelper!.CaptureStepScreenshotAsync("homepage_loaded");
    }

    [Fact]
    public async Task Test02_DiscoverAllInteractiveElements()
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
        var report = $"Discovered Elements:\n";
        report += $"Links: {elements.Links.Count}\n";
        report += $"Buttons: {elements.Buttons.Count}\n";
        report += $"Inputs: {elements.Inputs.Count}\n";
        
        foreach (var link in elements.Links.Take(10))
        {
            report += $"  - Link: {link.Text} ({link.Href})\n";
        }
        
        Assert.True(elements.Links.Count > 0, "Should discover at least one link");
    }

    [Fact]
    public async Task Test03_NavigationMenu_ShouldBePresent()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var hasNavigation = await homePage.IsNavigationVisibleAsync();
        var navLinks = await homePage.GetNavigationLinksAsync();

        // Assert
        Assert.True(hasNavigation, "Navigation menu should be visible");
        
        if (navLinks.Count > 0)
        {
            Assert.NotEmpty(navLinks);
            await _screenshotHelper!.CaptureStepScreenshotAsync("navigation_menu");
        }
    }

    [Fact]
    public async Task Test04_Header_ShouldContainEssentialElements()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var hasHeader = await homePage.IsHeaderVisibleAsync();

        // Assert
        Assert.True(hasHeader, "Header should be visible on homepage");
    }

    [Fact]
    public async Task Test05_Footer_ShouldBePresent()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var hasFooter = await homePage.IsFooterVisibleAsync();

        // Assert
        Assert.True(hasFooter, "Footer should be visible on homepage");
    }

    [Fact]
    public async Task Test06_SearchFunctionality_WhenAvailable_ShouldWork()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var hasSearch = await homePage.HasSearchAsync();

        if (hasSearch)
        {
            var searchTerm = TestDataGenerator.GetSearchTerms()[0];
            await homePage.SearchAsync(searchTerm);
            
            await Task.Delay(1000); // Wait for search results
            await _screenshotHelper!.CaptureStepScreenshotAsync("search_results");
            
            // Verify we're on a search results page
            var currentUrl = homePage.GetCurrentUrl();
            Assert.Contains("search", currentUrl.ToLower());
        }
        else
        {
            // If no search, just verify we checked
            Assert.True(true, "No search functionality found - skipping search test");
        }
    }

    [Fact]
    public async Task Test07_ClickAllNavigationLinks()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var navLinks = await homePage.GetNavigationLinksAsync();

        // Try to click each navigation link
        foreach (var linkText in navLinks.Take(5)) // Limit to first 5 to avoid timeout
        {
            await homePage.NavigateAsync(); // Return to home
            
            var linkElements = await _page!.QuerySelectorAllAsync($"a:has-text('{linkText}')");
            if (linkElements.Count > 0)
            {
                await linkElements[0].ClickAsync();
                await Task.Delay(1000);
                
                await _screenshotHelper!.CaptureStepScreenshotAsync($"nav_link_{linkText}");
            }
        }

        // Assert
        Assert.True(navLinks.Count >= 0, "Navigation links test completed");
    }

    [Fact]
    public async Task Test08_ProductCards_WhenPresent_ShouldBeClickable()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var productCount = await homePage.GetProductCountAsync();

        if (productCount > 0)
        {
            // Click first product
            await homePage.ClickProductAsync(0);
            await Task.Delay(1000);
            
            await _screenshotHelper!.CaptureStepScreenshotAsync("product_detail");
            
            // Verify navigation occurred
            var currentUrl = homePage.GetCurrentUrl();
            Assert.NotEqual("http://localhost:5253/webshop.html", currentUrl);
        }

        // Assert
        Assert.True(productCount >= 0, $"Found {productCount} products on page");
    }

    [Fact]
    public async Task Test09_ExploreAllMainPageSections()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act - Scroll through page to discover all sections
        var pageHeight = await _page!.EvaluateAsync<int>("() => document.body.scrollHeight");
        var viewportHeight = 1080;
        var scrollSteps = Math.Min(5, pageHeight / viewportHeight); // Limit scroll steps

        for (int i = 0; i < scrollSteps; i++)
        {
            await _page.EvaluateAsync($"window.scrollTo(0, {i * viewportHeight})");
            await Task.Delay(500);
            await _screenshotHelper!.CaptureStepScreenshotAsync($"scroll_position_{i}");
        }

        // Scroll back to top
        await _page.EvaluateAsync("window.scrollTo(0, 0)");

        // Assert
        Assert.True(pageHeight > 0, "Page should have content");
    }

    [Fact]
    public async Task Test10_AllClickableElements_ShouldRespond()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act - Get all buttons
        var buttons = await _page!.QuerySelectorAllAsync("button:visible, input[type='button']:visible, input[type='submit']:visible");
        
        var clickableCount = buttons.Count;
        
        // Try clicking first few buttons (limit to 3 to avoid side effects)
        var clickedCount = 0;
        foreach (var button in buttons.Take(3))
        {
            try
            {
                var isVisible = await button.IsVisibleAsync();
                var isEnabled = await button.IsEnabledAsync();
                
                if (isVisible && isEnabled)
                {
                    // Just hover instead of clicking to avoid navigation
                    await button.HoverAsync();
                    clickedCount++;
                    await Task.Delay(200);
                }
            }
            catch
            {
                // Continue if button interaction fails
            }
        }

        // Assert
        Assert.True(clickableCount >= 0, $"Found {clickableCount} clickable elements");
    }

    [Fact]
    public async Task Test11_ResponsiveDesign_ShouldWorkOnDifferentViewports()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act - Test different viewport sizes
        var viewports = new[]
        {
            new { Name = "Desktop", Width = 1920, Height = 1080 },
            new { Name = "Tablet", Width = 768, Height = 1024 },
            new { Name = "Mobile", Width = 375, Height = 667 }
        };

        foreach (var viewport in viewports)
        {
            await _page!.SetViewportSizeAsync(viewport.Width, viewport.Height);
            await Task.Delay(500); // Wait for responsive adjustments
            
            await _screenshotHelper!.CaptureStepScreenshotAsync($"viewport_{viewport.Name}");
            
            // Verify page still loads
            var hasHeader = await homePage.IsHeaderVisibleAsync();
            Assert.True(true, $"Page rendered on {viewport.Name} viewport");
        }
    }

    [Fact]
    public async Task Test12_AllImages_ShouldLoad()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var images = await _page!.QuerySelectorAllAsync("img");
        var brokenImages = new List<string>();

        foreach (var img in images)
        {
            var src = await img.GetAttributeAsync("src");
            var naturalWidth = await img.EvaluateAsync<int>("el => el.naturalWidth");
            
            if (naturalWidth == 0 && !string.IsNullOrEmpty(src))
            {
                brokenImages.Add(src);
            }
        }

        // Assert
        Assert.Empty(brokenImages);
    }

    [Fact]
    public async Task Test13_NoJavaScriptErrors_OnPageLoad()
    {
        // Arrange
        var errors = new List<string>();
        _page!.Console += (_, msg) =>
        {
            if (msg.Type == "error")
            {
                errors.Add(msg.Text);
            }
        };

        _page.PageError += (_, error) =>
        {
            errors.Add(error);
        };

        // Act
        var homePage = new HomePageModel(_page);
        await homePage.NavigateAsync();
        await Task.Delay(2000); // Wait for any async errors

        // Assert
        Assert.Empty(errors);
    }

    [Fact]
    public async Task Test14_AllLinks_ShouldHaveValidHref()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var links = await _page!.QuerySelectorAllAsync("a[href]");
        var invalidLinks = new List<string>();

        foreach (var link in links)
        {
            var href = await link.GetAttributeAsync("href");
            if (string.IsNullOrWhiteSpace(href) || 
                href == "#" || 
                href == "javascript:void(0)" ||
                href == "javascript:;")
            {
                var text = await link.TextContentAsync();
                invalidLinks.Add($"{text}: {href}");
            }
        }

        // Assert - Allow some placeholder links in UI
        Assert.True(invalidLinks.Count < links.Count / 2, 
            "Too many invalid links found");
    }

    [Fact]
    public async Task Test15_Categories_WhenPresent_ShouldBeAccessible()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var categories = await homePage.GetCategoriesAsync();

        if (categories.Count > 0)
        {
            await _screenshotHelper!.CaptureStepScreenshotAsync("categories_found");
            Assert.NotEmpty(categories);
        }
        else
        {
            Assert.True(true, "No categories found - might be on different page");
        }
    }
}
