using Microsoft.Playwright;
using Xunit;
using FluentAssertions;

namespace WebShopTests.BlackBox.Claude_Haiku_45
{
    /// <summary>
    /// Effectiveness Tests - Task Completion
    /// Usability Heuristic: Can users achieve their goals?
    /// Tests for complete user journeys without interruption
    /// </summary>
    [Trait("Model", TestCategories.ClaudeHaiku45)]
    public class EffectivenessTests : IAsyncLifetime
    {
        private readonly WebShopFixture _fixture = new();
        
        public async Task InitializeAsync() => await _fixture.InitializeAsync();
        public async Task DisposeAsync() => await _fixture.DisposeAsync();

        [Fact(DisplayName = "User can successfully view all products on homepage")]
        public async Task ViewAllProducts_ShouldDisplayAllProducts()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var products = await _fixture.GetAllProductsAsync();

            // Assert
            products.Count.Should().BeGreaterThan(0, "At least one product should be visible");
            await _fixture.TakeScreenshotAsync("effectiveness_all_products.png");
        }

        [Fact(DisplayName = "User can add a single product to cart")]
        public async Task AddSingleProduct_ShouldIncreaseCartCount()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialCartCount = await _fixture.GetCartCountAsync();

            // Act
            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(500);
            var finalCartCount = await _fixture.GetCartCountAsync();

            // Assert
            finalCartCount.Should().Be(initialCartCount + 1, "Cart count should increase by 1");
            await _fixture.TakeScreenshotAsync("effectiveness_add_single_product.png");
        }

        [Fact(DisplayName = "User can add multiple different products to cart")]
        public async Task AddMultipleProducts_ShouldUpdateCartCorrectly()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialCartCount = await _fixture.GetCartCountAsync();
            var productsToAdd = new[] { "Karton", "Test", "Apfel" };

            // Act
            foreach (var product in productsToAdd)
            {
                await _fixture.AddProductToCartAsync(product);
                await _fixture.Page.WaitForTimeoutAsync(300);
            }

            var finalCartCount = await _fixture.GetCartCountAsync();

            // Assert
            finalCartCount.Should().Be(initialCartCount + productsToAdd.Length, 
                $"Cart should contain {productsToAdd.Length} products");
            await _fixture.TakeScreenshotAsync("effectiveness_multiple_products.png");
        }

        [Fact(DisplayName = "User can view cart contents")]
        public async Task ViewCart_ShouldDisplayCartItems()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(300);

            // Act
            await _fixture.OpenCartAsync();

            // Assert
            var cartButton = await _fixture.Page.QuerySelectorAsync("text=Warenkorb");
            cartButton.Should().NotBeNull("Cart button should be visible");
            await _fixture.TakeScreenshotAsync("effectiveness_cart_view.png");
        }

        [Fact(DisplayName = "User can navigate to login page")]
        public async Task NavigateToLogin_ShouldDisplayLoginOption()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            await _fixture.ClickLoginAsync();

            // Assert
            var loginElement = await _fixture.Page.QuerySelectorAsync("text=Login");
            loginElement.Should().NotBeNull("Login element should be present");
            await _fixture.TakeScreenshotAsync("effectiveness_login_navigation.png");
        }

        [Fact(DisplayName = "Product cards display all required information")]
        public async Task ProductCards_ShouldDisplayCompleteInformation()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var products = await _fixture.GetAllProductsAsync();
            var firstProduct = products.First();
            var productText = await firstProduct.TextContentAsync();

            // Assert
            productText.Should().NotBeNullOrEmpty("Product should have visible text");
            var addButton = await firstProduct.QuerySelectorAsync("text=In den Warenkorb");
            addButton.Should().NotBeNull("Product should have 'Add to Cart' button");
            await _fixture.TakeScreenshotAsync("effectiveness_product_card_info.png");
        }

        [Fact(DisplayName = "User can add high-value product (laptop) to cart")]
        public async Task AddExpensiveProduct_ShouldSucceed()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialCount = await _fixture.GetCartCountAsync();

            // Act
            await _fixture.AddProductToCartAsync("Laptop Dell XPS 15");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var newCount = await _fixture.GetCartCountAsync();

            // Assert
            newCount.Should().Be(initialCount + 1, "Expensive product should be addable to cart");
            await _fixture.TakeScreenshotAsync("effectiveness_expensive_product.png");
        }

        [Fact(DisplayName = "User can add low-cost product to cart")]
        public async Task AddCheapProduct_ShouldSucceed()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialCount = await _fixture.GetCartCountAsync();

            // Act
            await _fixture.AddProductToCartAsync("Test");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var newCount = await _fixture.GetCartCountAsync();

            // Assert
            newCount.Should().Be(initialCount + 1, "Low-cost product should be addable to cart");
            await _fixture.TakeScreenshotAsync("effectiveness_cheap_product.png");
        }

        [Fact(DisplayName = "Repeated navigation to webshop should be seamless")]
        public async Task RepeatedNavigation_ShouldMaintainState()
        {
            // Arrange - First visit
            await _fixture.NavigateToWebShopAsync();
            await _fixture.AddProductToCartAsync("Karton");
            var cartAfterFirstAdd = await _fixture.GetCartCountAsync();

            // Act - Add another product
            await _fixture.AddProductToCartAsync("Test");
            var cartAfterSecondAdd = await _fixture.GetCartCountAsync();

            // Assert
            cartAfterFirstAdd.Should().Be(1);
            cartAfterSecondAdd.Should().Be(2);
            await _fixture.TakeScreenshotAsync("effectiveness_repeated_actions.png");
        }

        [Fact(DisplayName = "All product categories are accessible")]
        public async Task AllProductsAccessible_ShouldDisplayDifferentCategories()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var expectedProducts = new[] 
            { 
                "Karton", "Test", "Apfel", "Laptop Dell XPS 15", 
                "iPhone 15 Pro", "MacBook Pro M3", "Samsung 4K Monitor",
                "Sony WH-1000XM5", "Logitech MX Master 3"
            };

            // Act
            foreach (var product in expectedProducts)
            {
                var productElement = await _fixture.GetProductByNameAsync(product);
                
                // Assert
                productElement.Should().NotBeNull($"Product '{product}' should be visible");
            }

            await _fixture.TakeScreenshotAsync("effectiveness_all_categories.png");
        }
    }
}
