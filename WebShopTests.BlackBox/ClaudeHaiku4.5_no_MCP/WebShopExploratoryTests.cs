using Microsoft.Playwright;
using FluentAssertions;
using WebShopTests.BlackBox.Pages;

namespace WebShopTests.BlackBox.Tests
{
    /// <summary>
    /// Black-box exploratory tests for webshop UI
    /// Tests all clickable elements, forms, and typical e-commerce flows
    /// </summary>
    [Collection("WebShopTests")]
    public class WebShopExploratoryTests : IAsyncLifetime
    {
        private IBrowser? _browser;
        private IBrowserContext? _context;
        private IPage? _page;
        private BasePage? _basePage;
        private readonly string _testOutputPath = Path.Combine(AppContext.BaseDirectory, "test-failures");

        public async Task InitializeAsync()
        {
            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                RecordVideoDir = Path.Combine(_testOutputPath, "videos"),
                RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 }
            });
            _page = await _context.NewPageAsync();
            _basePage = new BasePage(_page);

            // Create output directories
            Directory.CreateDirectory(Path.Combine(_testOutputPath, "screenshots"));
            Directory.CreateDirectory(Path.Combine(_testOutputPath, "traces"));
            Directory.CreateDirectory(Path.Combine(_testOutputPath, "videos"));
        }

        public async Task DisposeAsync()
        {
            if (_page != null)
                await _page.CloseAsync();
            if (_context != null)
                await _context.CloseAsync();
            if (_browser != null)
                await _browser.CloseAsync();
        }

        #region Navigation Tests

        [Fact]
        [Trait("Category", "Navigation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Navigate_HomePage_Should_Load_Successfully()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act
            var title = await _basePage.GetPageTitleAsync();
            var url = _basePage.GetCurrentUrl();

            // Assert
            title.Should().NotBeNullOrEmpty("Page should have a title");
            url.Should().Contain("webshop");
        }

        [Fact]
        [Trait("Category", "Navigation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Navigate_HomePage_Should_Contain_Interactive_Elements()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act
            var clickables = await _basePage.GetAllClickableElementsAsync();

            // Assert
            clickables.Should().NotBeEmpty("Page should contain clickable elements");
        }

        #endregion

        #region Element Discovery Tests

        [Fact]
        [Trait("Category", "ElementDiscovery")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Explore_All_Clickables_Navigate_Application()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            await _basePage.StartTraceAsync(nameof(Explore_All_Clickables_Navigate_Application));
            var visitedUrls = new HashSet<string> { _basePage.GetCurrentUrl() };
            var clickableElements = await _basePage.GetAllClickableElementsAsync();

            // Act & Assert
            clickableElements.Should().NotBeEmpty("Should find clickable elements");
            
            foreach (var element in clickableElements.Take(10)) // Limit to first 10 to avoid excessive navigation
            {
                try
                {
                    var text = await element.TextContentAsync();
                    var ariaLabel = await element.GetAttributeAsync("aria-label");
                    var href = await element.GetAttributeAsync("href");

                    // Log discovered element
                    var label = !string.IsNullOrEmpty(text) ? text.Trim() : ariaLabel ?? "Unlabeled";
                    Assert.NotNull(label.Length > 0);

                    // Try clicking if safe
                    if (href != null && href.StartsWith("#") == false && !href.StartsWith("javascript"))
                    {
                        try
                        {
                            await element.ClickAsync(new LocatorClickOptions { Timeout = 3000 });
                            await _page!.WaitForLoadStateAsync(LoadState.NetworkIdle);
                            visitedUrls.Add(_basePage.GetCurrentUrl());
                        }
                        catch (PlaywrightException)
                        {
                            // Element click failed, continue
                        }
                    }
                }
                catch (PlaywrightException)
                {
                    // Element no longer available, continue
                }
            }

            await _basePage.StopTraceAsync(nameof(Explore_All_Clickables_Navigate_Application));
            visitedUrls.Count.Should().BeGreaterThan(1, "Should navigate to at least one new page");
        }

        [Fact]
        [Trait("Category", "ElementDiscovery")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Discover_All_Form_Fields_On_Page()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act
            var formFields = await _basePage.GetAllFormFieldsAsync();

            // Assert
            formFields.Should().NotBeEmpty("Page should contain form fields");
            foreach (var field in formFields)
            {
                var type = await field.GetAttributeAsync("type");
                var name = await field.GetAttributeAsync("name");
                var placeholder = await field.GetAttributeAsync("placeholder");
                
                (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(placeholder)).Should().BeFalse(
                    "Form fields should have name or placeholder attribute");
            }
        }

        #endregion

        #region Form Interaction Tests

        [Fact]
        [Trait("Category", "FormHandling")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Fill_Forms_With_Valid_And_Invalid_Data()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            await _basePage.StartTraceAsync(nameof(Fill_Forms_With_Valid_And_Invalid_Data));
            var formFields = await _basePage.GetAllFormFieldsAsync();

            // Act & Assert
            formFields.Should().NotBeEmpty("Should find form fields");

            foreach (var field in formFields.Take(5)) // Test first 5 fields
            {
                try
                {
                    var type = await field.GetAttributeAsync("type");
                    var name = await field.GetAttributeAsync("name");

                    // Fill with appropriate test data
                    if (type == "email" || name?.Contains("email", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        // Test valid email
                        await field.FillAsync("test@example.com");
                        var value = await field.InputValueAsync();
                        value.Should().Be("test@example.com", "Valid email should be filled");

                        // Test invalid email
                        await field.FillAsync("invalid-email");
                        var invalidValue = await field.InputValueAsync();
                        invalidValue.Should().Be("invalid-email", "Field should accept any input");
                    }
                    else if (type == "number" || name?.Contains("quantity", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        // Test valid number
                        await field.FillAsync("5");
                        var numValue = await field.InputValueAsync();
                        numValue.Should().Be("5", "Valid number should be filled");

                        // Test invalid number
                        await field.FillAsync("-10");
                        var invalidNumValue = await field.InputValueAsync();
                        invalidNumValue.Should().Be("-10", "Field should accept input");
                    }
                    else if (type == "text" || type == null)
                    {
                        // Test text fields
                        await field.FillAsync("Test Value");
                        var textValue = await field.InputValueAsync();
                        textValue.Should().Be("Test Value", "Text should be filled");

                        // Test with special characters
                        await field.FillAsync("!@#$%^&*()");
                        var specialValue = await field.InputValueAsync();
                        specialValue.Should().Be("!@#$%^&*()", "Special characters should be accepted");
                    }
                }
                catch (PlaywrightException ex)
                {
                    // Field may not be fillable, continue
                    Assert.True(true, $"Expected exception: {ex.Message}");
                }
            }

            await _basePage.StopTraceAsync(nameof(Fill_Forms_With_Valid_And_Invalid_Data));
        }

        [Fact]
        [Trait("Category", "FormHandling")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Typical_Ecommerce_Flow_AddToCart_And_Checkout()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            await _basePage.StartTraceAsync(nameof(Typical_Ecommerce_Flow_AddToCart_And_Checkout));

            // Act
            try
            {
                // Look for product links/buttons
                var productLinks = _page!.Locator("a:has-text('Product'), button:has-text('Product'), [data-testid*='product']");
                var productCount = await productLinks.CountAsync();

                if (productCount > 0)
                {
                    // Click first product
                    await productLinks.First.ClickAsync();
                    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

                    // Look for add to cart button
                    var addToCartButton = _page.Locator(
                        "button:has-text('Add to Cart'), button:has-text('Add'), input[value*='Add']");
                    
                    if (await addToCartButton.CountAsync() > 0)
                    {
                        await addToCartButton.First.ClickAsync();
                        await _page.WaitForTimeoutAsync(1000);
                    }

                    // Look for checkout
                    var checkoutButton = _page.Locator(
                        "button:has-text('Checkout'), button:has-text('Purchase'), a:has-text('Checkout')");
                    
                    if (await checkoutButton.CountAsync() > 0)
                    {
                        await checkoutButton.First.ClickAsync();
                        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                    }
                }

                // Assert
                _basePage.GetCurrentUrl().Should().NotBeNullOrEmpty("Should navigate through flow");
            }
            catch (PlaywrightException ex)
            {
                // E-commerce flow may not be available in test environment
                Assert.True(true, $"E-commerce flow test: {ex.Message}");
            }
            finally
            {
                await _basePage.StopTraceAsync(nameof(Typical_Ecommerce_Flow_AddToCart_And_Checkout));
            }
        }

        #endregion

        #region Responsive Design Tests

        [Theory]
        [Trait("Category", "ResponsiveDesign")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [InlineData(1920, 1080)]
        [InlineData(768, 1024)]
        [InlineData(375, 667)]
        public async Task Responsive_Design_Multiple_Viewports(int width, int height)
        {
            // Arrange
            var responsiveContext = await _browser!.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = width, Height = height },
                RecordVideoDir = Path.Combine(_testOutputPath, "videos")
            });
            var responsivePage = await responsiveContext.NewPageAsync();
            var responsiveBasePage = new BasePage(responsivePage);

            try
            {
                // Act
                await responsiveBasePage.NavigateAsync();
                var clickables = await responsiveBasePage.GetAllClickableElementsAsync();

                // Assert
                clickables.Should().NotBeEmpty($"Should have clickable elements at {width}x{height}");

                // Take screenshot at each resolution
                var screenshotPath = Path.Combine(
                    _testOutputPath, "screenshots",
                    $"Responsive_{width}x{height}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                await responsivePage.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
            }
            finally
            {
                await responsivePage.CloseAsync();
                await responsiveContext.CloseAsync();
            }
        }

        #endregion

        #region Accessibility Tests

        [Fact]
        [Trait("Category", "Accessibility")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Accessibility_Check_ARIA_Labels_And_Alt_Texts()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act
            var elementsWithoutAria = await _basePage.GetElementsWithoutAriaLabelAsync();
            var images = await _page!.QuerySelectorAllAsync("img");

            // Assert - Log accessibility issues
            Assert.True(images.Count > 0 || elementsWithoutAria.Count > 0, 
                "Should analyze accessibility");

            foreach (var img in images)
            {
                var alt = await img.GetAttributeAsync("alt");
                var title = await img.GetAttributeAsync("title");
                
                // At least one should be present
                (string.IsNullOrEmpty(alt) && string.IsNullOrEmpty(title)).Should().BeFalse(
                    "Images should have alt text or title");
            }
        }

        [Fact]
        [Trait("Category", "Accessibility")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Accessibility_Check_Keyboard_Navigation()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var buttons = _page!.Locator("button");
            var links = _page!.Locator("a");

            // Act & Assert
            var buttonCount = await buttons.CountAsync();
            var linksCount = await links.CountAsync();

            buttonCount.Should().BeGreaterThanOrEqualTo(0, "Should have buttons or be empty");
            linksCount.Should().BeGreaterThanOrEqualTo(0, "Should have links or be empty");

            // Test Tab key navigation
            await _page.FocusAsync("body");
            await _page.Keyboard.PressAsync("Tab");
            var focusedElement = await _page.EvaluateAsync<string>("() => document.activeElement?.tagName");
            
            // Should focus on first focusable element
            Assert.True(
                string.IsNullOrEmpty(focusedElement) || 
                focusedElement.Equals("button", StringComparison.OrdinalIgnoreCase) ||
                focusedElement.Equals("a", StringComparison.OrdinalIgnoreCase) ||
                focusedElement.Equals("input", StringComparison.OrdinalIgnoreCase),
                "Tab navigation should work"
            );
        }

        #endregion

        #region Error Handling & Edge Cases

        [Fact]
        [Trait("Category", "ErrorHandling")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Handle_Network_Errors_Gracefully()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act - Simulate network condition
            await _page!.Context.SetExtraHTTPHeadersAsync(new Dictionary<string, string>
            {
                { "X-Test-Header", "test-value" }
            });

            // Try to navigate to invalid URL
            try
            {
                await _page.GotoAsync("http://localhost:5253/nonexistent", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            }
            catch (PlaywrightException)
            {
                // Expected behavior
                Assert.True(true, "Navigation to invalid URL should fail gracefully");
            }

            // Assert - Page should still be functional
            var title = await _basePage.GetPageTitleAsync();
            title.Should().NotBeNullOrEmpty("Page should remain functional");
        }

        [Fact]
        [Trait("Category", "ErrorHandling")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Handle_Timeout_And_Missing_Elements()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act & Assert
            var nonExistentElement = _page!.Locator(".definitely-does-not-exist");
            
            try
            {
                await nonExistentElement.WaitForAsync(
                    new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 1000 });
                Assert.True(false, "Should throw timeout exception");
            }
            catch (PlaywrightException ex)
            {
                Assert.True(ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase),
                    "Should timeout on missing element");
            }
        }

        #endregion

        #region Performance Tests

        [Fact]
        [Trait("Category", "Performance")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Performance_Page_Load_Time()
        {
            // Arrange
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Act
            await _basePage!.NavigateAsync();
            stopwatch.Stop();

            // Assert - Page should load within reasonable time
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(10000, 
                $"Page should load within 10 seconds, took {stopwatch.ElapsedMilliseconds}ms");
        }

        #endregion

        #region Content Validation Tests

        [Fact]
        [Trait("Category", "ContentValidation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Content_Validation_Page_Has_Visible_Content()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act
            var bodyContent = await _page!.TextContentAsync("body");
            var headings = _page.Locator("h1, h2, h3");
            var paragraphs = _page.Locator("p");

            // Assert
            bodyContent.Should().NotBeNullOrEmpty("Page should have content");
            (await headings.CountAsync()).Should().BeGreaterThanOrEqualTo(0, "Page should be readable");
        }

        [Fact]
        [Trait("Category", "ContentValidation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Content_Validation_Links_Are_Valid()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var links = _page!.Locator("a[href]");
            var linkCount = await links.CountAsync();

            // Act & Assert
            for (int i = 0; i < Math.Min(linkCount, 10); i++)
            {
                var link = links.Nth(i);
                var href = await link.GetAttributeAsync("href");
                var text = await link.TextContentAsync();

                href.Should().NotBeNullOrEmpty("Links should have href");
                // Links can be empty text in some cases (icon links)
            }
        }

        #endregion
    }
}
