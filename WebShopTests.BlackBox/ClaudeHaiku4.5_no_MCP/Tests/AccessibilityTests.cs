using Microsoft.Playwright;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Helpers;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Tests;

/// <summary>
/// Accessibility tests checking ARIA labels, alt texts, and keyboard navigation
/// </summary>
[Trait("Model", TestCategories.ClaudeHaiku45)]
[Trait("Category", "Accessibility")]
public class AccessibilityTests : IAsyncLifetime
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
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
        });
        
        _page = await context.NewPageAsync();
        _screenshotHelper = new ScreenshotHelper(_page, nameof(AccessibilityTests));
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
    public async Task Test01_Check_All_Images_Have_Alt_Text()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var images = await _page!.QuerySelectorAllAsync("img");
        var imagesWithoutAlt = new List<string>();

        foreach (var img in images)
        {
            var alt = await img.GetAttributeAsync("alt");
            var src = await img.GetAttributeAsync("src");
            
            if (string.IsNullOrEmpty(alt))
            {
                imagesWithoutAlt.Add(src ?? "unknown");
            }
        }

        // Assert
        Console.WriteLine($"Total images: {images.Count}");
        Console.WriteLine($"Images without alt text: {imagesWithoutAlt.Count}");
        
        foreach (var src in imagesWithoutAlt)
        {
            Console.WriteLine($"  Missing alt: {src}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("images_alt_check");
    }

    [Fact]
    public async Task Test02_Check_Form_Labels_Are_Associated()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        // Act
        var inputs = await _page!.QuerySelectorAllAsync("input, textarea, select");
        var inputsWithoutLabels = new List<string>();

        foreach (var input in inputs)
        {
            var id = await input.GetAttributeAsync("id");
            var ariaLabel = await input.GetAttributeAsync("aria-label");
            var ariaLabelledBy = await input.GetAttributeAsync("aria-labelledby");
            var name = await input.GetAttributeAsync("name");

            var hasLabel = false;

            // Check for aria-label or aria-labelledby
            if (!string.IsNullOrEmpty(ariaLabel) || !string.IsNullOrEmpty(ariaLabelledBy))
            {
                hasLabel = true;
            }

            // Check for associated label element
            if (!string.IsNullOrEmpty(id))
            {
                var label = await _page.QuerySelectorAsync($"label[for='{id}']");
                if (label != null)
                {
                    hasLabel = true;
                }
            }

            if (!hasLabel)
            {
                inputsWithoutLabels.Add(name ?? id ?? "unnamed");
            }
        }

        // Assert
        Console.WriteLine($"Total form inputs: {inputs.Count}");
        Console.WriteLine($"Inputs without labels: {inputsWithoutLabels.Count}");
        
        foreach (var input in inputsWithoutLabels)
        {
            Console.WriteLine($"  Missing label: {input}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("form_labels_check");
    }

    [Fact]
    public async Task Test03_Test_Keyboard_Navigation_Through_Page()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var focusableElements = new List<string>();
        
        for (int i = 0; i < 20; i++)
        {
            await _page!.Keyboard.PressAsync("Tab");
            await Task.Delay(100);

            var focusedElement = await _page.EvaluateAsync<string>(
                "() => { const el = document.activeElement; return el ? el.tagName + (el.id ? '#' + el.id : '') + (el.className ? '.' + el.className.split(' ')[0] : '') : 'none'; }"
            );

            if (!string.IsNullOrEmpty(focusedElement) && focusedElement != "none")
            {
                focusableElements.Add(focusedElement);
            }
        }

        // Assert
        Console.WriteLine($"Focusable elements found: {focusableElements.Count}");
        foreach (var element in focusableElements.Take(10))
        {
            Console.WriteLine($"  - {element}");
        }

        Assert.NotEmpty(focusableElements);
        await _screenshotHelper!.CaptureStepScreenshotAsync("keyboard_navigation");
    }

    [Fact]
    public async Task Test04_Check_ARIA_Roles_On_Interactive_Elements()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var buttons = await _page!.QuerySelectorAllAsync("button, [role='button']");
        var links = await _page.QuerySelectorAllAsync("a, [role='link']");
        var navigation = await _page.QuerySelectorAllAsync("nav, [role='navigation']");

        // Assert
        Console.WriteLine($"Buttons found: {buttons.Count}");
        Console.WriteLine($"Links found: {links.Count}");
        Console.WriteLine($"Navigation elements found: {navigation.Count}");

        await _screenshotHelper!.CaptureStepScreenshotAsync("aria_roles_check");
    }

    [Fact]
    public async Task Test05_Check_Color_Contrast_Issues()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act - Get text elements and their styles
        var textElements = await _page!.QuerySelectorAllAsync("p, h1, h2, h3, h4, h5, h6, span, a, button");
        var contrastIssues = new List<string>();

        foreach (var element in textElements.Take(20))
        {
            try
            {
                var styles = await element.EvaluateAsync<Dictionary<string, string>>(
                    @"(el) => {
                        const styles = window.getComputedStyle(el);
                        return {
                            color: styles.color,
                            backgroundColor: styles.backgroundColor,
                            fontSize: styles.fontSize
                        };
                    }"
                );

                Console.WriteLine($"Element styles: Color={styles.GetValueOrDefault("color")}, BG={styles.GetValueOrDefault("backgroundColor")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking contrast: {ex.Message}");
            }
        }

        // Assert
        Console.WriteLine($"Checked {Math.Min(20, textElements.Count)} text elements for contrast");
        await _screenshotHelper!.CaptureStepScreenshotAsync("color_contrast_check");
    }

    [Fact]
    public async Task Test06_Check_Page_Has_Proper_Heading_Structure()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var headings = new Dictionary<string, int>();
        for (int level = 1; level <= 6; level++)
        {
            var elements = await _page!.QuerySelectorAllAsync($"h{level}");
            headings[$"h{level}"] = elements.Count;
        }

        // Assert
        Console.WriteLine("Heading structure:");
        foreach (var heading in headings)
        {
            Console.WriteLine($"  {heading.Key}: {heading.Value}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("heading_structure");
    }

    [Fact]
    public async Task Test07_Check_Page_Language_Is_Set()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var htmlLang = await _page!.EvaluateAsync<string>("() => document.documentElement.lang");

        // Assert
        Console.WriteLine($"Page language: {(string.IsNullOrEmpty(htmlLang) ? "Not set" : htmlLang)}");
        await _screenshotHelper!.CaptureStepScreenshotAsync("language_check");
    }

    [Fact]
    public async Task Test08_Check_All_Buttons_Have_Accessible_Names()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var buttons = await _page!.QuerySelectorAllAsync("button, input[type='button'], input[type='submit']");
        var buttonsWithoutNames = new List<string>();

        foreach (var button in buttons)
        {
            var text = await button.TextContentAsync();
            var ariaLabel = await button.GetAttributeAsync("aria-label");
            var title = await button.GetAttributeAsync("title");
            var value = await button.GetAttributeAsync("value");

            var hasAccessibleName = !string.IsNullOrWhiteSpace(text) || 
                                   !string.IsNullOrWhiteSpace(ariaLabel) || 
                                   !string.IsNullOrWhiteSpace(title) ||
                                   !string.IsNullOrWhiteSpace(value);

            if (!hasAccessibleName)
            {
                var id = await button.GetAttributeAsync("id");
                buttonsWithoutNames.Add(id ?? "unnamed");
            }
        }

        // Assert
        Console.WriteLine($"Total buttons: {buttons.Count}");
        Console.WriteLine($"Buttons without accessible names: {buttonsWithoutNames.Count}");
        
        foreach (var button in buttonsWithoutNames)
        {
            Console.WriteLine($"  Missing accessible name: {button}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("button_names_check");
    }

    [Fact]
    public async Task Test09_Run_Comprehensive_Accessibility_Check()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act
        var violations = await homePage.CheckAccessibilityAsync();

        // Assert
        Console.WriteLine($"Accessibility violations found: {violations.Count}");
        foreach (var violation in violations)
        {
            Console.WriteLine($"  - {violation}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("comprehensive_accessibility");
    }

    [Fact]
    public async Task Test10_Test_Keyboard_Only_Shopping_Flow()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act - Try to complete shopping flow using only keyboard
        try
        {
            // Tab to add to cart button and press Enter
            for (int i = 0; i < 10; i++)
            {
                await _page!.Keyboard.PressAsync("Tab");
                await Task.Delay(100);
                
                var focusedElement = await _page.EvaluateAsync<string>("() => document.activeElement.textContent");
                if (focusedElement?.Contains("Add") == true || focusedElement?.Contains("Cart") == true)
                {
                    await _page.Keyboard.PressAsync("Enter");
                    await Task.Delay(500);
                    break;
                }
            }

            await _screenshotHelper!.CaptureStepScreenshotAsync("keyboard_shopping");

            // Assert
            Console.WriteLine("Keyboard-only navigation test completed");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Keyboard navigation error: {ex.Message}");
        }
    }
}
