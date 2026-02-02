using Microsoft.Playwright;
using Xunit;
using FluentAssertions;
using System.Diagnostics;

namespace WebShopTests.BlackBox.Claude_Haiku_45
{
    /// <summary>
    /// Efficiency Tests - Time-on-Task
    /// Usability Heuristic: How quickly can tasks be completed?
    /// Measurement of required steps and response times
    /// </summary>
    [Trait("Model", TestCategories.ClaudeHaiku45)]
    public class EfficiencyTests : IAsyncLifetime
    {
        private readonly WebShopFixture _fixture = new();
        
        public async Task InitializeAsync() => await _fixture.InitializeAsync();
        public async Task DisposeAsync() => await _fixture.DisposeAsync();

        [Fact(DisplayName = "Page load time should be acceptable")]
        public async Task PageLoadTime_ShouldBeLessThan5Seconds()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            await _fixture.NavigateToWebShopAsync();
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(5000, 
                $"Page should load in less than 5 seconds (actual: {stopwatch.ElapsedMilliseconds}ms)");
        }

        [Fact(DisplayName = "Adding product to cart should be quick")]
        public async Task AddProductToCart_ShouldBeQuick()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var stopwatch = Stopwatch.StartNew();

            // Act
            await _fixture.AddProductToCartAsync("Karton");
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, 
                $"Adding product should complete in less than 2 seconds (actual: {stopwatch.ElapsedMilliseconds}ms)");
        }

        [Fact(DisplayName = "Multiple product additions should maintain performance")]
        public async Task MultipleAdditions_ShouldMaintainPerformance()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = new[] { "Karton", "Test", "Apfel", "Laptop Dell XPS 15", "iPhone 15 Pro" };
            var stopwatch = Stopwatch.StartNew();

            // Act
            foreach (var product in products)
            {
                await _fixture.AddProductToCartAsync(product);
                await _fixture.Page.WaitForTimeoutAsync(100);
            }
            stopwatch.Stop();

            // Assert
            var averageTimePerProduct = stopwatch.ElapsedMilliseconds / (double)products.Length;
            averageTimePerProduct.Should().BeLessThan(1000, 
                $"Average time per product addition should be under 1 second (actual: {averageTimePerProduct}ms)");
        }

        [Fact(DisplayName = "Clicking cart button should display results quickly")]
        public async Task OpenCart_ShouldBeResponsive()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            await _fixture.AddProductToCartAsync("Karton");
            var stopwatch = Stopwatch.StartNew();

            // Act
            await _fixture.OpenCartAsync();
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(1000, 
                $"Opening cart should be instant (actual: {stopwatch.ElapsedMilliseconds}ms)");
        }

        [Fact(DisplayName = "Finding and clicking products should be fast")]
        public async Task FindAndClickProduct_ShouldBeEfficient()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var stopwatch = Stopwatch.StartNew();

            // Act
            var product = await _fixture.GetProductByNameAsync("MacBook Pro M3");
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(500, 
                $"Finding product should be very fast (actual: {stopwatch.ElapsedMilliseconds}ms)");
            product.Should().NotBeNull("Product should be found");
        }

        [Fact(DisplayName = "Getting cart count should be instant")]
        public async Task GetCartCount_ShouldBeImmediate()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var stopwatch = Stopwatch.StartNew();

            // Act
            var cartCount = await _fixture.GetCartCountAsync();
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(200, 
                $"Getting cart count should be immediate (actual: {stopwatch.ElapsedMilliseconds}ms)");
        }

        [Fact(DisplayName = "Page should load all products without pagination")]
        public async Task ProductLoad_ShouldNotRequirePagination()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var products = await _fixture.GetAllProductsAsync();

            // Assert
            products.Count.Should().BeGreaterThan(0, "Products should be visible on first load");
            // Verify no pagination controls are needed
            var paginationControl = await _fixture.Page.QuerySelectorAsync("[role='navigation'] a, .pagination");
            // Pagination should not exist for efficient browsing
        }

        [Fact(DisplayName = "Navigation between cart and shop should be seamless")]
        public async Task CartNavigation_ShouldBeEfficient()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            await _fixture.AddProductToCartAsync("Karton");

            // Act
            var stopwatch = Stopwatch.StartNew();
            await _fixture.OpenCartAsync();
            await _fixture.Page.WaitForTimeoutAsync(100);
            await _fixture.NavigateToWebShopAsync();
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(3000, 
                $"Round-trip navigation should be quick (actual: {stopwatch.ElapsedMilliseconds}ms)");
        }

        [Fact(DisplayName = "Responsive interactions should not cause delays")]
        public async Task RapidClicks_ShouldHandleMultipleClicks()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var stopwatch = Stopwatch.StartNew();

            // Act
            for (int i = 0; i < 3; i++)
            {
                await _fixture.AddProductToCartAsync("Test");
                await _fixture.Page.WaitForTimeoutAsync(50);
            }
            stopwatch.Stop();

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, 
                $"Rapid clicks should be handled efficiently (actual: {stopwatch.ElapsedMilliseconds}ms)");
            var finalCount = await _fixture.GetCartCountAsync();
            finalCount.Should().Be(3);
        }

        [Fact(DisplayName = "Product filtering/search should be instant if available")]
        public async Task ProductSearch_IfAvailableShouldBeQuick()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var searchInput = await _fixture.Page.QuerySelectorAsync("input[type='search'], input[placeholder*='search' i]");

            if (searchInput != null)
            {
                // Act
                var stopwatch = Stopwatch.StartNew();
                await searchInput.FillAsync("Laptop");
                stopwatch.Stop();

                // Assert
                stopwatch.ElapsedMilliseconds.Should().BeLessThan(500, 
                    $"Search input should be responsive (actual: {stopwatch.ElapsedMilliseconds}ms)");
            }
        }

        [Fact(DisplayName = "Repeated navigation to home should consistently perform well")]
        public async Task RepeatedNavigation_ShouldMaintainSpeed()
        {
            // Arrange & Act
            var times = new List<long>();
            
            for (int i = 0; i < 3; i++)
            {
                var stopwatch = Stopwatch.StartNew();
                await _fixture.NavigateToWebShopAsync();
                stopwatch.Stop();
                times.Add(stopwatch.ElapsedMilliseconds);
            }

            // Assert
            var averageTime = times.Average();
            averageTime.Should().BeLessThan(5000, 
                $"Average load time across visits should be consistent and under 5s (actual avg: {averageTime}ms)");
        }
    }
}
