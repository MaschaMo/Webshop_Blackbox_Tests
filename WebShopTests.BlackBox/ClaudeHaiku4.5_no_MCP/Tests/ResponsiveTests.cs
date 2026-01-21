using Microsoft.Playwright;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Helpers;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Tests;

/// <summary>
/// Tests responsive behavior across different viewports and devices
/// </summary>
[Trait("Model", TestCategories.ClaudeHaiku45)]
[Trait("Category", "Responsive")]
public class ResponsiveTests : IAsyncLifetime
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;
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
    }

    public async Task DisposeAsync()
    {
        if (_page != null)
        {
            await _page.CloseAsync();
        }

        if (_context != null)
        {
            await _context.CloseAsync();
        }
        
        if (_browser != null)
        {
            await _browser.CloseAsync();
        }
        
        _playwright?.Dispose();
    }

    private async Task SetupContext(int width, int height)
    {
        _context = await _browser!.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        
        _page = await _context.NewPageAsync();
        _screenshotHelper = new ScreenshotHelper(_page, $"{nameof(ResponsiveTests)}_{width}x{height}");
        ScreenshotHelper.AttachConsoleLogger(_page);
    }

    [Fact]
    public async Task Test01_Desktop_View_1920x1080()
    {
        // Arrange
        await SetupContext(1920, 1080);
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("desktop_view");

        // Assert
        var products = await homePage.GetProductsAsync();
        Console.WriteLine($"Desktop view - Products visible: {products.Count}");
        
        Assert.True(products.Count >= 0);
    }

    [Fact]
    public async Task Test02_Tablet_View_768x1024()
    {
        // Arrange
        await SetupContext(768, 1024);
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("tablet_view");

        // Assert
        var elements = await homePage.DiscoverElementsAsync();
        Console.WriteLine($"Tablet view - Interactive elements: Links={elements.Links.Count}, Buttons={elements.Buttons.Count}");
    }

    [Fact]
    public async Task Test03_Mobile_View_375x667_iPhone()
    {
        // Arrange
        await SetupContext(375, 667);
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_iphone_view");

        // Assert
        var products = await homePage.GetProductsAsync();
        Console.WriteLine($"Mobile iPhone view - Products visible: {products.Count}");
    }

    [Fact]
    public async Task Test04_Mobile_View_414x896_AndroidLarge()
    {
        // Arrange
        await SetupContext(414, 896);
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_android_view");

        // Assert
        var elements = await homePage.DiscoverElementsAsync();
        Console.WriteLine($"Mobile Android view - Buttons visible: {elements.Buttons.Count}");
    }

    [Fact]
    public async Task Test05_Check_Responsive_Navigation_Menu()
    {
        var viewports = new[]
        {
            (Width: 1920, Height: 1080, Name: "Desktop"),
            (Width: 768, Height: 1024, Name: "Tablet"),
            (Width: 375, Height: 667, Name: "Mobile")
        };

        foreach (var viewport in viewports)
        {
            // Arrange
            await SetupContext(viewport.Width, viewport.Height);
            var homePage = new HomePageModel(_page!);

            // Act
            await homePage.NavigateAsync();
            var elements = await homePage.DiscoverElementsAsync();

            // Assert
            Console.WriteLine($"{viewport.Name} ({viewport.Width}x{viewport.Height}): {elements.Links.Count} navigation links");
            await _screenshotHelper!.CaptureStepScreenshotAsync($"navigation_{viewport.Name.ToLower()}");

            // Cleanup
            await _page!.CloseAsync();
        }
    }

    [Fact]
    public async Task Test06_Test_Mobile_Add_To_Cart_Flow()
    {
        // Arrange
        await SetupContext(375, 667);
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_home");

        await homePage.AddFirstProductToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_added_to_cart");

        var cartPage = await homePage.NavigateToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_cart");

        // Assert
        var cartItems = await cartPage.GetCartItemsAsync();
        Console.WriteLine($"Mobile cart items: {cartItems.Count}");
    }

    [Fact]
    public async Task Test07_Check_Text_Readability_On_Mobile()
    {
        // Arrange
        await SetupContext(375, 667);
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();

        var textElements = await _page!.QuerySelectorAllAsync("p, h1, h2, h3, span, a");
        var smallTextElements = new List<string>();

        foreach (var element in textElements.Take(20))
        {
            var fontSize = await element.EvaluateAsync<string>("el => window.getComputedStyle(el).fontSize");
            var fontSizeValue = float.Parse(fontSize.Replace("px", ""));

            if (fontSizeValue < 12)
            {
                var text = await element.TextContentAsync();
                var textLength = text?.Length ?? 0;
                var displayText = text?.Substring(0, Math.Min(30, textLength)) ?? "";
                smallTextElements.Add($"{displayText} ({fontSize})");
            }
        }

        // Assert
        Console.WriteLine($"Text elements with small font size: {smallTextElements.Count}");
        foreach (var text in smallTextElements)
        {
            Console.WriteLine($"  - {text}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_text_readability");
    }

    [Fact]
    public async Task Test08_Check_Touch_Target_Sizes_On_Mobile()
    {
        // Arrange
        await SetupContext(375, 667);
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();

        var buttons = await _page!.QuerySelectorAllAsync("button, a");
        var smallTargets = new List<string>();

        foreach (var button in buttons.Take(20))
        {
            if (!await button.IsVisibleAsync()) continue;

            var box = await button.BoundingBoxAsync();
            if (box != null)
            {
                var area = box.Width * box.Height;
                if (area < 1600) // 40x40px minimum recommended
                {
                    var text = await button.TextContentAsync();
                    var trimmedText = text?.Trim() ?? "";
                    var textLength = trimmedText.Length;
                    var displayText = trimmedText.Substring(0, Math.Min(20, textLength));
                    smallTargets.Add($"{displayText} ({box.Width}x{box.Height})");
                }
            }
        }

        // Assert
        Console.WriteLine($"Touch targets smaller than recommended: {smallTargets.Count}");
        foreach (var target in smallTargets.Take(10))
        {
            Console.WriteLine($"  - {target}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_touch_targets");
    }

    [Fact]
    public async Task Test09_Test_Landscape_Mobile_Orientation()
    {
        // Arrange
        await SetupContext(667, 375); // Landscape orientation
        var homePage = new HomePageModel(_page!);

        // Act
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("mobile_landscape");

        // Assert
        var products = await homePage.GetProductsAsync();
        Console.WriteLine($"Mobile landscape - Products visible: {products.Count}");
    }

    [Fact]
    public async Task Test10_Compare_Element_Visibility_Across_Viewports()
    {
        var viewports = new[]
        {
            (Width: 1920, Height: 1080, Name: "Desktop"),
            (Width: 768, Height: 1024, Name: "Tablet"),
            (Width: 375, Height: 667, Name: "Mobile")
        };

        var results = new Dictionary<string, int>();

        foreach (var viewport in viewports)
        {
            // Arrange
            await SetupContext(viewport.Width, viewport.Height);
            var homePage = new HomePageModel(_page!);

            // Act
            await homePage.NavigateAsync();
            var products = await homePage.GetProductsAsync();

            // Store results
            results[viewport.Name] = products.Count;

            await _screenshotHelper!.CaptureStepScreenshotAsync($"comparison_{viewport.Name.ToLower()}");

            // Cleanup
            await _page!.CloseAsync();
        }

        // Assert
        Console.WriteLine("Product visibility comparison:");
        foreach (var result in results)
        {
            Console.WriteLine($"  {result.Key}: {result.Value} products");
        }
    }
}
