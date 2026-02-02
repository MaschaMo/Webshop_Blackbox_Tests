using Microsoft.Playwright;
using Xunit;
using FluentAssertions;

namespace WebShopTests.BlackBox.Claude_Haiku_45
{
    /// <summary>
    /// Consistency Tests - Uniformity & Predictability
    /// Usability Heuristic: Is the interface consistent across the application?
    /// Tests for uniform navigation, element placement, and terminology
    /// </summary>
    [Trait("Model", TestCategories.ClaudeHaiku45)]
    public class ConsistencyTests : IAsyncLifetime
    {
        private readonly WebShopFixture _fixture = new();
        
        public async Task InitializeAsync() => await _fixture.InitializeAsync();
        public async Task DisposeAsync() => await _fixture.DisposeAsync();

        [Fact(DisplayName = "All product cards should have consistent structure")]
        public async Task ProductCards_ShouldHaveConsistentStructure()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = await _fixture.GetAllProductsAsync();

            // Act & Assert
            foreach (var product in products)
            {
                var productText = await product.TextContentAsync();
                productText.Should().NotBeNullOrEmpty("Each product should have text");
                
                var addButton = await product.QuerySelectorAsync("button, text=In den Warenkorb");
                addButton.Should().NotBeNull("Each product should have an add button");
            }

            await _fixture.TakeScreenshotAsync("consistency_product_structure.png");
        }

        [Fact(DisplayName = "Cart count display should always be visible")]
        public async Task CartCount_ShouldAlwaysBeVisible()
        {
            // Arrange & Act
            await _fixture.NavigateToWebShopAsync();
            var firstCount = await _fixture.GetCartCountAsync();

            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var secondCount = await _fixture.GetCartCountAsync();

            await _fixture.AddProductToCartAsync("Test");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var thirdCount = await _fixture.GetCartCountAsync();

            // Assert - Cart count should always be accessible
            firstCount.Should().Be(0);
            secondCount.Should().Be(1);
            thirdCount.Should().Be(2);
            await _fixture.TakeScreenshotAsync("consistency_cart_visibility.png");
        }

        [Fact(DisplayName = "Navigation buttons should be in consistent locations")]
        public async Task NavigationElements_ShouldBeConsistentlyPlaced()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var loginButton = await _fixture.Page.QuerySelectorAsync("text=Login");
            var cartButton = await _fixture.Page.QuerySelectorAsync("text=Warenkorb");
            var title = await _fixture.Page.QuerySelectorAsync("text=KNMR Webshop");

            // Assert - All navigation elements should exist
            loginButton.Should().NotBeNull("Login button should be present");
            cartButton.Should().NotBeNull("Cart button should be present");
            title.Should().NotBeNull("Title should be present");
            await _fixture.TakeScreenshotAsync("consistency_navigation_placement.png");
        }

        [Fact(DisplayName = "Product prices should be consistently displayed")]
        public async Task ProductPrices_ShouldBeConsistentlyFormatted()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = await _fixture.GetAllProductsAsync();

            // Act & Assert
            int pricesFound = 0;
            foreach (var product in products)
            {
                var productText = await product.TextContentAsync();
                if (productText != null && productText.Contains("€"))
                {
                    pricesFound++;
                }
            }

            pricesFound.Should().BeGreaterThan(0, "Products should display prices in consistent format");
            await _fixture.TakeScreenshotAsync("consistency_price_format.png");
        }

        [Fact(DisplayName = "Add to cart buttons should have consistent labels")]
        public async Task AddToCartButtons_ShouldHaveConsistentLabel()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = await _fixture.GetAllProductsAsync();

            // Act & Assert
            foreach (var product in products)
            {
                var productText = await product.TextContentAsync();
                productText.Should().Contain("In den Warenkorb", 
                    "All products should have consistently labeled 'Add to Cart' button");
            }

            await _fixture.TakeScreenshotAsync("consistency_button_labels.png");
        }

        [Fact(DisplayName = "Page header should remain consistent after navigation")]
        public async Task PageHeader_ShouldRemainConsistent()
        {
            // Arrange & Act
            await _fixture.NavigateToWebShopAsync();
            var headerBefore = await _fixture.Page.QuerySelectorAsync("text=KNMR Webshop");

            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var headerAfter = await _fixture.Page.QuerySelectorAsync("text=KNMR Webshop");

            // Assert - Header should persist
            headerBefore.Should().NotBeNull();
            headerAfter.Should().NotBeNull();
            await _fixture.TakeScreenshotAsync("consistency_header.png");
        }

        [Fact(DisplayName = "Footer should remain consistent throughout session")]
        public async Task Footer_ShouldRemainConsistent()
        {
            // Arrange & Act
            await _fixture.NavigateToWebShopAsync();
            var footerBefore = await _fixture.Page.QuerySelectorAsync("text=/©.*KNMR/");

            await _fixture.AddProductToCartAsync("Test");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var footerAfter = await _fixture.Page.QuerySelectorAsync("text=/©.*KNMR/");

            // Assert - Footer should persist
            footerBefore.Should().NotBeNull("Footer should be visible initially");
            footerAfter.Should().NotBeNull("Footer should remain after interaction");
            await _fixture.TakeScreenshotAsync("consistency_footer.png");
        }

        [Fact(DisplayName = "All clickable elements should respond consistently")]
        public async Task ClickableElements_ShouldRespondConsistently()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var clickables = await _fixture.GetAllClickableElementsAsync();

            // Act & Assert
            clickables.Count.Should().BeGreaterThan(0, "There should be clickable elements");

            // Each clickable should be reachable and responsive
            int clickableCount = 0;
            foreach (var element in clickables.Take(5)) // Test first 5
            {
                var isVisible = await element.IsVisibleAsync();
                if (isVisible)
                    clickableCount++;
            }

            clickableCount.Should().BeGreaterThan(0, "At least some clickable elements should be visible");
            await _fixture.TakeScreenshotAsync("consistency_clickables.png");
        }

        [Fact(DisplayName = "Product list should be consistently organized")]
        public async Task ProductList_ShouldBeConsistentlyOrganized()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = await _fixture.GetAllProductsAsync();

            // Act & Assert
            products.Count.Should().BeGreaterThan(0);
            
            // All products should be visible and accessible
            foreach (var product in products)
            {
                var isVisible = await product.IsVisibleAsync();
                isVisible.Should().BeTrue("All products should be visible");
            }

            await _fixture.TakeScreenshotAsync("consistency_product_organization.png");
        }

        [Fact(DisplayName = "Repeated actions should produce consistent results")]
        public async Task RepeatedActions_ShouldProduceConsistentResults()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act - Add same product 3 times and check consistency
            var cartCounts = new List<int>();
            
            for (int i = 0; i < 3; i++)
            {
                await _fixture.AddProductToCartAsync("Apfel");
                await _fixture.Page.WaitForTimeoutAsync(200);
                cartCounts.Add(await _fixture.GetCartCountAsync());
            }

            // Assert - Each action should increase count by 1
            cartCounts[0].Should().Be(1);
            cartCounts[1].Should().Be(2);
            cartCounts[2].Should().Be(3);
            await _fixture.TakeScreenshotAsync("consistency_repeated_actions.png");
        }

        [Fact(DisplayName = "Product emoji icons should be consistently displayed")]
        public async Task ProductEmojis_ShouldBeConsistentlyDisplayed()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = await _fixture.GetAllProductsAsync();

            // Act & Assert
            int emojiCount = 0;
            foreach (var product in products)
            {
                var text = await product.TextContentAsync();
                // Check for emoji presence
                if (text != null && (text.Contains("📦") || text.Contains("✅") || text.Contains("🍎") || 
                                     text.Contains("💻") || text.Contains("📱") || text.Contains("🖥️") || 
                                     text.Contains("🎧") || text.Contains("🖱️")))
                {
                    emojiCount++;
                }
            }

            emojiCount.Should().BeGreaterThan(0, "Products should use emojis consistently");
            await _fixture.TakeScreenshotAsync("consistency_emojis.png");
        }

        [Fact(DisplayName = "Page viewport should be consistent")]
        public async Task PageViewport_ShouldRemainConsistent()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialSize = _fixture.Page.ViewportSize;

            // Act
            await _fixture.AddProductToCartAsync("Karton");
            var afterActionSize = _fixture.Page.ViewportSize;

            // Assert - Viewport should not change
            initialSize.Should().Be(afterActionSize, "Viewport should remain consistent");
            initialSize?.Width.Should().Be(1920);
            initialSize?.Height.Should().Be(1080);
            await _fixture.TakeScreenshotAsync("consistency_viewport.png");
        }
    }
}
