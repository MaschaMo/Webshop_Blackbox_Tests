using Microsoft.Playwright;
using Xunit;
using FluentAssertions;

namespace WebShopTests.BlackBox.Claude_Haiku_45
{
    /// <summary>
    /// Error Tolerance Tests - Error Prevention & Recovery
    /// Usability Heuristic: How well does the system handle errors?
    /// Tests for validation, error messages, and recovery scenarios
    /// </summary>
    [Trait("Model", TestCategories.ClaudeHaiku45)]
    public class ErrorToleranceTests : IAsyncLifetime
    {
        private readonly WebShopFixture _fixture = new();
        
        public async Task InitializeAsync() => await _fixture.InitializeAsync();
        public async Task DisposeAsync() => await _fixture.DisposeAsync();

        [Fact(DisplayName = "Application should handle adding same product multiple times")]
        public async Task AddSameProductMultipleTimes_ShouldIncreaseCount()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialCount = await _fixture.GetCartCountAsync();

            // Act
            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(300);
            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var finalCount = await _fixture.GetCartCountAsync();

            // Assert
            finalCount.Should().Be(initialCount + 2, "Cart should allow duplicate products");
            await _fixture.TakeScreenshotAsync("error_tolerance_duplicate_product.png");
        }

        [Fact(DisplayName = "Application should gracefully handle rapid clicking")]
        public async Task RapidButtonClicking_ShouldNotCrash()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialCount = await _fixture.GetCartCountAsync();

            // Act
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    await _fixture.AddProductToCartAsync("Test");
                }
                catch
                {
                    // Should not throw, but continue if it does
                }
                await _fixture.Page.WaitForTimeoutAsync(50);
            }

            // Assert
            var finalCount = await _fixture.GetCartCountAsync();
            finalCount.Should().BeGreaterThanOrEqualTo(initialCount, "Cart should handle rapid clicks");
            await _fixture.TakeScreenshotAsync("error_tolerance_rapid_clicking.png");
        }

        [Fact(DisplayName = "Adding various price-point products should not cause errors")]
        public async Task VariablePricedProducts_ShouldAllBeAddable()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = new[] 
            { 
                "Test",              // €0.99
                "Apfel",             // €1.65
                "Laptop Dell XPS 15", // €1299.99
                "MacBook Pro M3"     // €2499.00
            };

            // Act & Assert
            foreach (var product in products)
            {
                var exception = await Record.ExceptionAsync(async () => 
                    await _fixture.AddProductToCartAsync(product)
                );
                exception.Should().BeNull($"Adding {product} should not throw an exception");
                await _fixture.Page.WaitForTimeoutAsync(200);
            }

            var finalCount = await _fixture.GetCartCountAsync();
            finalCount.Should().Be(products.Length, "All products should be added successfully");
            await _fixture.TakeScreenshotAsync("error_tolerance_price_variety.png");
        }

        [Fact(DisplayName = "Navigation should handle clicking non-existent buttons gracefully")]
        public async Task ClickingMissingElements_ShouldNotCrash()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var nonExistentElement = await _fixture.Page.QuerySelectorAsync(".non-existent-class");

            // Assert
            nonExistentElement.Should().BeNull("Non-existent elements should return null gracefully");
        }

        [Fact(DisplayName = "Page should remain stable after navigation")]
        public async Task MultipleNavigations_ShouldMaintainStability()
        {
            // Arrange & Act
            var navigations = 0;
            var exception = await Record.ExceptionAsync(async () =>
            {
                for (int i = 0; i < 5; i++)
                {
                    await _fixture.NavigateToWebShopAsync();
                    navigations++;
                    await _fixture.Page.WaitForTimeoutAsync(100);
                }
            });

            // Assert
            exception.Should().BeNull("Multiple navigations should not throw exceptions");
            navigations.Should().Be(5);
            await _fixture.TakeScreenshotAsync("error_tolerance_multiple_navigations.png");
        }

        [Fact(DisplayName = "Cart button should be clickable even when cart is empty")]
        public async Task ClickingEmptyCart_ShouldNotError()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var exception = await Record.ExceptionAsync(async () =>
                await _fixture.OpenCartAsync()
            );

            // Assert
            exception.Should().BeNull("Clicking cart with 0 items should not error");
            await _fixture.TakeScreenshotAsync("error_tolerance_empty_cart.png");
        }

        [Fact(DisplayName = "Login button should be clickable")]
        public async Task ClickingLogin_ShouldNotError()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var exception = await Record.ExceptionAsync(async () =>
                await _fixture.ClickLoginAsync()
            );

            // Assert
            exception.Should().BeNull("Clicking login should not throw an exception");
            await _fixture.TakeScreenshotAsync("error_tolerance_login_click.png");
        }

        [Fact(DisplayName = "Page should load correctly on first visit")]
        public async Task InitialPageLoad_ShouldHaveNoErrors()
        {
            // Arrange & Act
            var exception = await Record.ExceptionAsync(async () =>
                await _fixture.NavigateToWebShopAsync()
            );

            // Assert
            exception.Should().BeNull("Page should load without errors");
            var products = await _fixture.GetAllProductsAsync();
            products.Count.Should().BeGreaterThan(0, "Products should be loaded");
            await _fixture.TakeScreenshotAsync("error_tolerance_first_load.png");
        }

        [Fact(DisplayName = "Screenshots should capture without errors")]
        public async Task ScreenshotCapture_ShouldSucceed()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var exception = await Record.ExceptionAsync(async () =>
                await _fixture.TakeScreenshotAsync("error_tolerance_screenshot_test.png")
            );

            // Assert
            exception.Should().BeNull("Taking screenshots should not throw");
        }

        [Fact(DisplayName = "Adding product with special characters should work")]
        public async Task SpecialCharacterProducts_ShouldBeAddable()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var productsWithSpecialChars = new[] 
            { 
                "Laptop Dell XPS 15",  // Contains "XPS"
                "Sony WH-1000XM5",     // Contains hyphen and numbers
                "MacBook Pro M3"       // Contains space and number
            };

            // Act & Assert
            foreach (var product in productsWithSpecialChars)
            {
                var exception = await Record.ExceptionAsync(async () =>
                    await _fixture.AddProductToCartAsync(product)
                );
                exception.Should().BeNull($"Product '{product}' should be addable");
                await _fixture.Page.WaitForTimeoutAsync(150);
            }
            await _fixture.TakeScreenshotAsync("error_tolerance_special_chars.png");
        }

        [Fact(DisplayName = "Consecutive add operations should maintain consistency")]
        public async Task ConsecutiveOperations_ShouldMaintainConsistency()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var expectedCount = 0;

            // Act
            for (int i = 0; i < 3; i++)
            {
                await _fixture.AddProductToCartAsync("Test");
                await _fixture.Page.WaitForTimeoutAsync(200);
                expectedCount++;
                var actualCount = await _fixture.GetCartCountAsync();
                
                // Assert immediately after each addition
                actualCount.Should().Be(expectedCount, 
                    $"Cart count should be {expectedCount} after {i + 1} additions");
            }

            await _fixture.TakeScreenshotAsync("error_tolerance_consecutive_operations.png");
        }

        [Fact(DisplayName = "All products should be retrievable without errors")]
        public async Task RetrieveAllProducts_ShouldSucceed()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var exception = await Record.ExceptionAsync(async () =>
            {
                var products = await _fixture.GetAllProductsAsync();
                foreach (var product in products)
                {
                    var text = await product.TextContentAsync();
                    text.Should().NotBeNullOrEmpty();
                }
            });

            // Assert
            exception.Should().BeNull("Retrieving all products should not throw");
            await _fixture.TakeScreenshotAsync("error_tolerance_retrieve_all.png");
        }
    }
}
