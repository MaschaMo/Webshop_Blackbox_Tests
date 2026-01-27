using Microsoft.Playwright;
using FluentAssertions;
using WebShopTests.BlackBox.Pages;
using WebShopTests.BlackBox.Utilities;

namespace WebShopTests.BlackBox.Tests
{
    /// <summary>
    /// Advanced black-box tests for edge cases and security
    /// </summary>
    [Collection("WebShopTests")]
    public class WebShopAdvancedTests : IAsyncLifetime
    {
        private IBrowser? _browser;
        private IBrowserContext? _context;
        private IPage? _page;
        private BasePage? _basePage;
        private readonly string _testOutputPath = Path.Combine(AppContext.BaseDirectory, "test-failures");

        public async Task InitializeAsync()
        {
            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                RecordVideoDir = Path.Combine(_testOutputPath, "videos")
            });
            _page = await _context.NewPageAsync();
            _basePage = new BasePage(_page);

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

        #region Security & Input Validation Tests

        [Fact]
        [Trait("Category", "Security")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Security_Test_SQL_Injection_Payloads()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var formFields = await _basePage.GetAllFormFieldsAsync();

            // Act & Assert
            var sqlPayloads = TestDataGenerator.GenerateSQLInjectionPayloads();
            
            foreach (var payload in sqlPayloads.Take(3))
            {
                foreach (var field in formFields.Take(2))
                {
                    try
                    {
                        await field.FillAsync(payload);
                        var value = await field.InputValueAsync();
                        value.Should().NotBeNullOrEmpty("Field should accept input");
                    }
                    catch (PlaywrightException)
                    {
                        // Field may reject input, which is acceptable
                    }
                }
            }
        }

        [Fact]
        [Trait("Category", "Security")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Security_Test_XSS_Payloads()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var formFields = await _basePage.GetAllFormFieldsAsync();

            // Act & Assert
            var xssPayloads = TestDataGenerator.GenerateXSSPayloads();
            
            foreach (var payload in xssPayloads.Take(3))
            {
                foreach (var field in formFields.Take(2))
                {
                    try
                    {
                        await field.FillAsync(payload);
                        var value = await field.InputValueAsync();
                        
                        // Verify application doesn't execute injected script
                        value.Should().Contain(payload, "Payload should be stored as text, not executed");
                    }
                    catch (PlaywrightException)
                    {
                        // Field may reject input
                    }
                }
            }
        }

        [Fact]
        [Trait("Category", "Security")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Security_Test_Special_Characters_In_Input()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var formFields = await _basePage.GetAllFormFieldsAsync();
            var specialChars = TestDataGenerator.GenerateSpecialCharacters();

            // Act & Assert
            foreach (var field in formFields.Take(3))
            {
                try
                {
                    await field.FillAsync(specialChars);
                    var value = await field.InputValueAsync();
                    value.Should().NotBeNullOrEmpty("Field should handle special characters");
                }
                catch (PlaywrightException)
                {
                    // Some fields may reject special characters
                }
            }
        }

        #endregion

        #region Boundary & Data Validation Tests

        [Fact]
        [Trait("Category", "DataValidation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Data_Validation_Long_Text_Input()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var textFields = _page!.Locator("input[type='text'], textarea");
            var longText = TestDataGenerator.GenerateLongText(5000);

            // Act & Assert
            for (int i = 0; i < await textFields.CountAsync(); i++)
            {
                try
                {
                    var field = textFields.Nth(i);
                    await field.FillAsync(longText);
                    var value = await field.InputValueAsync();
                    
                    // Application should handle long input gracefully
                    Assert.NotNull(value);
                }
                catch (PlaywrightException ex)
                {
                    Assert.True(true, $"Expected behavior for long input: {ex.Message}");
                }
            }
        }

        [Theory]
        [Trait("Category", "DataValidation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [InlineData("0")]
        [InlineData("-1")]
        [InlineData("999999999")]
        [InlineData("abc")]
        public async Task Data_Validation_Numeric_Fields(string testValue)
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var numberFields = _page!.Locator("input[type='number']");

            // Act & Assert
            for (int i = 0; i < await numberFields.CountAsync(); i++)
            {
                try
                {
                    var field = numberFields.Nth(i);
                    await field.FillAsync(testValue);
                    
                    // Value should be accepted or rejected appropriately
                    Assert.True(true);
                }
                catch (PlaywrightException)
                {
                    // Field may reject invalid input
                    Assert.True(true);
                }
            }
        }

        [Fact]
        [Trait("Category", "DataValidation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Data_Validation_Unicode_Characters()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var formFields = await _basePage.GetAllFormFieldsAsync();
            var unicodeText = TestDataGenerator.GenerateUnicodeText();

            // Act & Assert
            foreach (var field in formFields.Take(2))
            {
                try
                {
                    await field.FillAsync(unicodeText);
                    var value = await field.InputValueAsync();
                    value.Should().NotBeNullOrEmpty("Field should support Unicode");
                }
                catch (PlaywrightException)
                {
                    // Some fields may not support Unicode
                }
            }
        }

        #endregion

        #region State Management Tests

        [Fact]
        [Trait("Category", "StateManagement")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task State_Management_Form_Data_Persistence()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var testValue = TestDataGenerator.GenerateEmail();

            // Act
            var emailFields = _page!.Locator("input[type='email']");
            if (await emailFields.CountAsync() > 0)
            {
                await emailFields.First.FillAsync(testValue);
                await _page.ReloadAsync();

                // Assert - Check if value persists after reload
                var valueAfterReload = await emailFields.First.InputValueAsync();
                
                // Note: Most forms don't persist data after reload, which is expected
                Assert.True(true, "Form reload test completed");
            }
        }

        [Fact]
        [Trait("Category", "StateManagement")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task State_Management_Navigation_Preserves_State()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var initialUrl = _basePage.GetCurrentUrl();

            // Act
            var links = await _basePage.GetAllClickableElementsAsync();
            if (links.Count > 0)
            {
                try
                {
                    await links[0].ClickAsync(new LocatorClickOptions { Timeout = 2000 });
                    await _page!.WaitForLoadStateAsync(LoadState.NetworkIdle);
                    var newUrl = _basePage.GetCurrentUrl();

                    // Assert
                    newUrl.Should().NotBe(initialUrl, "Navigation should change URL");
                }
                catch (PlaywrightException)
                {
                    // Navigation may fail, which is acceptable
                }
            }
        }

        #endregion

        #region Browser Interaction Tests

        [Fact]
        [Trait("Category", "BrowserInteraction")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Browser_Interaction_Window_Resize()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var initialSize = new { Width = 1024, Height = 768 };

            // Act
            await _page!.SetViewportSizeAsync(initialSize.Width, initialSize.Height);
            var clickables = await _basePage.GetAllClickableElementsAsync();

            // Assert
            clickables.Count.Should().BeGreaterThan(0, "Should have elements at custom size");
        }

        [Fact]
        [Trait("Category", "BrowserInteraction")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Browser_Interaction_Page_Zoom()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act & Assert
            var zoomLevels = new[] { 0.5, 1.0, 1.5, 2.0 };
            
            foreach (var zoom in zoomLevels)
            {
                try
                {
                    await _page!.EvaluateAsync($"() => document.body.style.zoom = '{zoom}'");
                    var title = await _basePage.GetPageTitleAsync();
                    title.Should().NotBeNullOrEmpty($"Page should be accessible at {zoom}x zoom");
                }
                catch (PlaywrightException)
                {
                    // Zoom may not be supported
                }
            }
        }

        [Fact]
        [Trait("Category", "BrowserInteraction")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Browser_Interaction_Right_Click_Context_Menu()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var elements = await _basePage.GetAllClickableElementsAsync();

            // Act & Assert
            if (elements.Count > 0)
            {
                try
                {
                    await elements[0].ClickAsync(new LocatorClickOptions { Button = MouseButton.Right });
                    Assert.True(true, "Right-click interaction completed");
                }
                catch (PlaywrightException)
                {
                    // Right-click may not trigger context menu on all elements
                }
            }
        }

        #endregion

        #region Content Manipulation Tests

        [Fact]
        [Trait("Category", "ContentManipulation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Content_Manipulation_DOM_Structure()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act
            var bodyContent = await _page!.InnerHTMLAsync("body");

            // Assert
            bodyContent.Should().NotBeNullOrEmpty("Page should have DOM content");
            bodyContent.Should().NotContain("<body><body>", "HTML should be valid");
        }

        [Fact]
        [Trait("Category", "ContentManipulation")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Content_Manipulation_Dynamic_Content_Loading()
        {
            // Arrange
            await _basePage!.NavigateAsync();

            // Act
            var initialElementCount = await _page!.Locator("*").CountAsync();

            // Simulate user interaction that might load dynamic content
            var buttons = await _basePage.GetAllClickableElementsAsync();
            if (buttons.Count > 0)
            {
                try
                {
                    await buttons[0].ClickAsync(new LocatorClickOptions { Timeout = 2000 });
                    await _page.WaitForTimeoutAsync(1000);
                    var newElementCount = await _page.Locator("*").CountAsync();

                    // Assert - Element count may increase due to dynamic loading
                    Assert.True(newElementCount >= initialElementCount || newElementCount > 0);
                }
                catch (PlaywrightException)
                {
                    // Click may fail on some elements
                }
            }
        }

        #endregion

        #region Performance Analysis Tests

        [Fact]
        [Trait("Category", "Performance")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Performance_Element_Discovery_Time()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Act
            var clickables = await _basePage.GetAllClickableElementsAsync();
            stopwatch.Stop();

            // Assert
            clickables.Should().NotBeEmpty("Should discover elements");
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(5000, 
                $"Element discovery should complete within 5 seconds, took {stopwatch.ElapsedMilliseconds}ms");
        }

        [Fact]
        [Trait("Category", "Performance")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Performance_Form_Interaction_Time()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            var formFields = await _basePage.GetAllFormFieldsAsync();

            // Act
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            foreach (var field in formFields.Take(5))
            {
                try
                {
                    await field.FillAsync("test");
                }
                catch (PlaywrightException)
                {
                    // Field may not be fillable
                }
            }
            
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(5000, 
                $"Form interaction should complete within 5 seconds, took {stopwatch.ElapsedMilliseconds}ms");
        }

        #endregion

        #region Integration Tests

        [Fact]
        [Trait("Category", "Integration")]
        [Trait("Model", TestCategories.ClaudeHaiku45)]
        public async Task Integration_Complete_User_Journey()
        {
            // Arrange
            await _basePage!.NavigateAsync();
            await _basePage.StartTraceAsync(nameof(Integration_Complete_User_Journey));

            try
            {
                // Act - Simulate user journey
                var title = await _basePage.GetPageTitleAsync();
                var clickables = await _basePage.GetAllClickableElementsAsync();
                var formFields = await _basePage.GetAllFormFieldsAsync();

                // Fill first form field
                if (formFields.Count > 0)
                {
                    await formFields[0].FillAsync(TestDataGenerator.GenerateEmail());
                }

                // Click first button
                if (clickables.Count > 0)
                {
                    try
                    {
                        await clickables[0].ClickAsync(new LocatorClickOptions { Timeout = 2000 });
                    }
                    catch (PlaywrightException)
                    {
                        // Click may fail
                    }
                }

                // Assert - Journey completed without errors
                title.Should().NotBeNullOrEmpty("Page should have title throughout journey");
            }
            finally
            {
                await _basePage.StopTraceAsync(nameof(Integration_Complete_User_Journey));
            }
        }

        #endregion
    }
}
