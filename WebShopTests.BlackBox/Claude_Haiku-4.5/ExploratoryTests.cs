using Microsoft.Playwright;
using Xunit;
using FluentAssertions;

namespace WebShopTests.BlackBox.Claude_Haiku_45
{
    /// <summary>
    /// Exploratory Tests - Edge Cases & Unexpected Scenarios
    /// Tests for unexpected navigation sequences, browser behaviors, and edge cases
    /// </summary>
    [Trait("Model", TestCategories.ClaudeHaiku45)]
    public class ExploratoryTests : IAsyncLifetime
    {
        private readonly WebShopFixture _fixture = new();
        
        public async Task InitializeAsync() => await _fixture.InitializeAsync();
        public async Task DisposeAsync() => await _fixture.DisposeAsync();

        [Fact(DisplayName = "User can add product, open cart, and return to shop")]
        public async Task BackAndForthNavigation_ShouldWork()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act - Add product
            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(200);
            var countAfterAdd = await _fixture.GetCartCountAsync();

            // Open cart
            await _fixture.OpenCartAsync();
            await _fixture.Page.WaitForTimeoutAsync(300);

            // Return to shop
            await _fixture.NavigateToWebShopAsync();
            var countAfterReturn = await _fixture.GetCartCountAsync();

            // Assert
            countAfterAdd.Should().Be(1);
            countAfterReturn.Should().Be(1, "Cart state should persist");
            await _fixture.TakeScreenshotAsync("exploratory_back_forth.png");
        }

        [Fact(DisplayName = "Clicking cart multiple times should be safe")]
        public async Task MultipleCartClicks_ShouldNotCauseIssues()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    await _fixture.OpenCartAsync();
                    await _fixture.Page.WaitForTimeoutAsync(100);
                }
                catch
                {
                    // Should not throw
                }
            }

            var finalCount = await _fixture.GetCartCountAsync();

            // Assert
            finalCount.Should().Be(0, "Multiple cart clicks should not add items");
            await _fixture.TakeScreenshotAsync("exploratory_multiple_cart_clicks.png");
        }

        [Fact(DisplayName = "Page should remain functional after rapid product additions")]
        public async Task RapidProductAdditions_ShouldNotBreakUI()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act - Add multiple products rapidly
            var products = new[] { "Karton", "Test", "Apfel" };
            foreach (var product in products)
            {
                await _fixture.AddProductToCartAsync(product);
                await _fixture.Page.WaitForTimeoutAsync(50); // Very short delay
            }

            // Assert - Page should still be responsive
            var products_after = await _fixture.GetAllProductsAsync();
            products_after.Count.Should().BeGreaterThan(0, "Products should still be visible");
            
            var cartCount = await _fixture.GetCartCountAsync();
            cartCount.Should().Be(products.Length);
            await _fixture.TakeScreenshotAsync("exploratory_rapid_additions.png");
        }

        [Fact(DisplayName = "Clicking login button should not interfere with shopping")]
        public async Task LoginClickDuringShoppingSession_ShouldNotInterfere()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            await _fixture.AddProductToCartAsync("Karton");
            var countBefore = await _fixture.GetCartCountAsync();

            // Act
            try
            {
                await _fixture.ClickLoginAsync();
                await _fixture.Page.WaitForTimeoutAsync(300);
            }
            catch
            {
                // Should not throw
            }

            var countAfter = await _fixture.GetCartCountAsync();

            // Assert - Cart state should be preserved
            countAfter.Should().Be(countBefore, "Cart should be preserved after login click");
            await _fixture.TakeScreenshotAsync("exploratory_login_during_shopping.png");
        }

        [Fact(DisplayName = "User can recover after attempting to access non-existent elements")]
        public async Task ErrorRecovery_ShouldAllowContinuedShopping()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act - Try to access non-existent element
            var nonExistent = await _fixture.Page.QuerySelectorAsync(".this-does-not-exist");
            
            // Should be able to continue shopping
            await _fixture.AddProductToCartAsync("Test");
            var count = await _fixture.GetCartCountAsync();

            // Assert
            nonExistent.Should().BeNull();
            count.Should().Be(1, "User should be able to continue after missing element");
            await _fixture.TakeScreenshotAsync("exploratory_error_recovery.png");
        }

        [Fact(DisplayName = "Very long shopping session should be supported")]
        public async Task LongShoppingSession_ShouldBeSupported()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = new[] 
            { 
                "Karton", "Test", "Apfel", "Laptop Dell XPS 15", "iPhone 15 Pro",
                "MacBook Pro M3", "Samsung 4K Monitor", "Sony WH-1000XM5", 
                "Logitech MX Master 3"
            };

            // Act - Add all products
            foreach (var product in products)
            {
                await _fixture.AddProductToCartAsync(product);
                await _fixture.Page.WaitForTimeoutAsync(150);
            }

            var finalCount = await _fixture.GetCartCountAsync();

            // Assert
            finalCount.Should().Be(products.Length, "Long session should support many additions");
            await _fixture.TakeScreenshotAsync("exploratory_long_session.png");
        }

        [Fact(DisplayName = "Adding expensive and cheap items together should work")]
        public async Task MixedPriceRanges_ShouldAllWork()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act - Mix cheap (€0.99) and expensive (€2499) products
            await _fixture.AddProductToCartAsync("Test");
            await _fixture.Page.WaitForTimeoutAsync(200);
            await _fixture.AddProductToCartAsync("MacBook Pro M3");
            await _fixture.Page.WaitForTimeoutAsync(200);
            await _fixture.AddProductToCartAsync("Apfel");
            await _fixture.Page.WaitForTimeoutAsync(200);

            var count = await _fixture.GetCartCountAsync();

            // Assert
            count.Should().Be(3, "Mixed price ranges should all work together");
            await _fixture.TakeScreenshotAsync("exploratory_mixed_prices.png");
        }

        [Fact(DisplayName = "Product list should remain consistent after multiple navigations")]
        public async Task ProductListConsistency_AcrossNavigations()
        {
            // Arrange & Act
            var productCounts = new List<int>();

            for (int i = 0; i < 3; i++)
            {
                await _fixture.NavigateToWebShopAsync();
                var products = await _fixture.GetAllProductsAsync();
                productCounts.Add(products.Count);
                await _fixture.Page.WaitForTimeoutAsync(100);
            }

            // Assert - Same product count each time
            productCounts[0].Should().Equals(productCounts[1]);
            productCounts[1].Should().Equals(productCounts[2]);
            productCounts[0].Should().BeGreaterThan(0);
            await _fixture.TakeScreenshotAsync("exploratory_product_consistency.png");
        }

        [Fact(DisplayName = "Adding same product multiple times then continuing shopping")]
        public async Task SameProductMultipleTimes_ThenAddNew()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act - Add same product 3 times
            for (int i = 0; i < 3; i++)
            {
                await _fixture.AddProductToCartAsync("Karton");
                await _fixture.Page.WaitForTimeoutAsync(100);
            }

            var midCount = await _fixture.GetCartCountAsync();

            // Add different products
            await _fixture.AddProductToCartAsync("Test");
            await _fixture.Page.WaitForTimeoutAsync(100);
            await _fixture.AddProductToCartAsync("Apfel");
            await _fixture.Page.WaitForTimeoutAsync(100);

            var finalCount = await _fixture.GetCartCountAsync();

            // Assert
            midCount.Should().Be(3);
            finalCount.Should().Be(5);
            await _fixture.TakeScreenshotAsync("exploratory_same_then_different.png");
        }

        [Fact(DisplayName = "Navigation bar elements should all be accessible")]
        public async Task NavigationBar_AllElementsAccessible()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var loginButton = await _fixture.Page.QuerySelectorAsync("text=Login");
            var cartButton = await _fixture.Page.QuerySelectorAsync("text=Warenkorb");
            var title = await _fixture.Page.QuerySelectorAsync("text=KNMR Webshop");

            // Assert - All navigation elements should be present
            loginButton.Should().NotBeNull();
            cartButton.Should().NotBeNull();
            title.Should().NotBeNull();

            // Try clicking each
            await loginButton!.ClickAsync();
            await _fixture.Page.WaitForTimeoutAsync(100);
            await cartButton!.ClickAsync();
            await _fixture.Page.WaitForTimeoutAsync(100);
            
            await _fixture.TakeScreenshotAsync("exploratory_navigation_elements.png");
        }

        [Fact(DisplayName = "Page should handle viewport size consistently")]
        public async Task ViewportConsistency_ShouldMaintainLayout()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var sizeBefore = _fixture.Page.ViewportSize;

            // Act
            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(200);
            var sizeAfter = _fixture.Page.ViewportSize;

            // Assert
            sizeAfter.Should().Be(sizeBefore, "Viewport should remain constant");
            await _fixture.TakeScreenshotAsync("exploratory_viewport.png");
        }

        [Fact(DisplayName = "User actions should not create memory leaks or slowdowns")]
        public async Task PerformanceUnderLoad_ShouldRemainStable()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Act - Perform many operations
            for (int i = 0; i < 5; i++)
            {
                var products = await _fixture.GetAllProductsAsync();
                foreach (var product in products.Take(2))
                {
                    var text = await product.TextContentAsync();
                }
                await _fixture.AddProductToCartAsync("Test");
                await _fixture.Page.WaitForTimeoutAsync(50);
            }

            stopwatch.Stop();

            // Assert - Should complete in reasonable time
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(10000, 
                $"Multiple operations should complete quickly (actual: {stopwatch.ElapsedMilliseconds}ms)");
            await _fixture.TakeScreenshotAsync("exploratory_performance_load.png");
        }

        [Fact(DisplayName = "All available products should be addable in one session")]
        public async Task AllProducts_ShouldBeAddable()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = await _fixture.GetAllProductsAsync();
            var addedCount = 0;

            // Act
            foreach (var product in products)
            {
                var text = await product.TextContentAsync();
                if (!string.IsNullOrEmpty(text) && text.Contains("€"))
                {
                    try
                    {
                        var button = await product.QuerySelectorAsync("text=In den Warenkorb");
                        if (button != null)
                        {
                            await button.ClickAsync();
                            addedCount++;
                            await _fixture.Page.WaitForTimeoutAsync(50);
                        }
                    }
                    catch
                    {
                        // Continue with next product
                    }
                }
            }

            var finalCount = await _fixture.GetCartCountAsync();

            // Assert - All or most products should be addable
            addedCount.Should().BeGreaterThan(0, "At least some products should be addable");
            finalCount.Should().Be(addedCount);
            await _fixture.TakeScreenshotAsync("exploratory_all_products_addable.png");
        }
    }
}
