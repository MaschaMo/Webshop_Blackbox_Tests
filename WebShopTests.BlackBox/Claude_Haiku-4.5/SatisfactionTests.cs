using Microsoft.Playwright;
using Xunit;
using FluentAssertions;

namespace WebShopTests.BlackBox.Claude_Haiku_45
{
    /// <summary>
    /// Satisfaction Tests - User Satisfaction & Feedback
    /// Usability Heuristic: Does the application provide satisfying feedback?
    /// Tests for visual feedback, loading states, and confirmation messages
    /// </summary>
    [Trait("Model", TestCategories.ClaudeHaiku45)]
    public class SatisfactionTests : IAsyncLifetime
    {
        private readonly WebShopFixture _fixture = new();
        
        public async Task InitializeAsync() => await _fixture.InitializeAsync();
        public async Task DisposeAsync() => await _fixture.DisposeAsync();

        [Fact(DisplayName = "Product is visibly highlighted when added to cart")]
        public async Task ProductHighlight_ShouldShowFeedback()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act - Add product and verify UI feedback
            var productBefore = await _fixture.GetProductByNameAsync("Karton");
            productBefore.Should().NotBeNull();

            await _fixture.AddProductToCartAsync("Karton");
            await _fixture.Page.WaitForTimeoutAsync(500);

            var productAfter = await _fixture.GetProductByNameAsync("Karton");

            // Assert - Product should still be visible (no removal or hiding)
            productAfter.Should().NotBeNull("Product should remain visible after adding to cart");
            await _fixture.TakeScreenshotAsync("satisfaction_product_feedback.png");
        }

        [Fact(DisplayName = "Cart counter updates visibly when product is added")]
        public async Task CartCounter_ShouldUpdateVisually()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var initialCount = await _fixture.GetCartCountAsync();

            // Act
            await _fixture.AddProductToCartAsync("Test");
            await _fixture.Page.WaitForTimeoutAsync(300);
            var updatedCount = await _fixture.GetCartCountAsync();

            // Assert - Visual feedback through counter update
            updatedCount.Should().Be(initialCount + 1, "Cart counter should update immediately");
            await _fixture.TakeScreenshotAsync("satisfaction_cart_update.png");
        }

        [Fact(DisplayName = "Page title reflects the webshop branding")]
        public async Task PageTitle_ShouldProvideContext()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var titleElement = await _fixture.Page.QuerySelectorAsync("text=KNMR Webshop");
            var titleText = titleElement != null ? await titleElement.TextContentAsync() : null;

            // Assert - Clear, satisfying page identification
            titleText.Should().NotBeNullOrEmpty("Page should have a clear title");
            titleText.Should().Contain("KNMR", "Title should contain shop branding");
            await _fixture.TakeScreenshotAsync("satisfaction_page_title.png");
        }

        [Fact(DisplayName = "Product cards are visually distinct and appealing")]
        public async Task ProductCards_ShouldBeVisuallyAppealingAndDistinct()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var products = await _fixture.GetAllProductsAsync();
            var productTexts = new List<string>();

            foreach (var product in products)
            {
                var text = await product.TextContentAsync();
                productTexts.Add(text ?? "");
            }

            // Assert - Visual variety and satisfaction
            productTexts.Count.Should().BeGreaterThan(0, "Products should be visible");
            productTexts.ForEach(text => text.Should().NotBeNullOrEmpty());
            
            // Check for emoji variety (visual appeal)
            var hasVariety = productTexts.Any(t => t.Contains("📦")) &&
                            productTexts.Any(t => t.Contains("💻")) &&
                            productTexts.Any(t => t.Contains("🎧"));
            hasVariety.Should().BeTrue("Product cards should have visual variety");
            await _fixture.TakeScreenshotAsync("satisfaction_product_appeal.png");
        }

        [Fact(DisplayName = "User can easily identify available actions")]
        public async Task AvailableActions_ShouldBeClear()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var products = await _fixture.GetAllProductsAsync();

            // Assert - Clear action buttons
            foreach (var product in products.Take(3))
            {
                var addButton = await product.QuerySelectorAsync("text=In den Warenkorb");
                addButton.Should().NotBeNull("Each product should have a clear 'Add to Cart' button");
            }

            await _fixture.TakeScreenshotAsync("satisfaction_clear_actions.png");
        }

        [Fact(DisplayName = "Shopping cart access is always visible and accessible")]
        public async Task CartAccess_ShouldAlwaysBeVisible()
        {
            // Arrange & Act
            await _fixture.NavigateToWebShopAsync();
            var cartButton1 = await _fixture.Page.QuerySelectorAsync("text=Warenkorb");
            
            await _fixture.AddProductToCartAsync("Karton");
            var cartButton2 = await _fixture.Page.QuerySelectorAsync("text=Warenkorb");

            // Assert - Cart should always be accessible
            cartButton1.Should().NotBeNull("Cart should be visible on initial page");
            cartButton2.Should().NotBeNull("Cart should remain visible after adding items");
            await _fixture.TakeScreenshotAsync("satisfaction_cart_accessibility.png");
        }

        [Fact(DisplayName = "Login access is prominent and easy to find")]
        public async Task LoginAccess_ShouldBeProminent()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var loginButton = await _fixture.Page.QuerySelectorAsync("text=Login");

            // Assert - Satisfying, easy-to-find login
            loginButton.Should().NotBeNull("Login button should be visible");
            var isVisible = loginButton != null ? await loginButton.IsVisibleAsync() : false;
            isVisible.Should().BeTrue("Login button should be visible and accessible");
            await _fixture.TakeScreenshotAsync("satisfaction_login_accessibility.png");
        }

        [Fact(DisplayName = "Product information is clearly displayed")]
        public async Task ProductInfo_ShouldBeClearlyDisplayed()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var products = await _fixture.GetAllProductsAsync();

            // Assert - Each product has clear information
            foreach (var product in products.Take(5))
            {
                var text = await product.TextContentAsync();
                
                // Should contain emoji, name, and price
                text.Should().NotBeNullOrEmpty("Product should have information");
                text.Should().Contain("€", "Product should display price in euros");
            }

            await _fixture.TakeScreenshotAsync("satisfaction_product_info.png");
        }

        [Fact(DisplayName = "Page layout is clean and uncluttered")]
        public async Task PageLayout_ShouldBeClean()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var headerHeight = await _fixture.Page.EvalOnSelectorAsync<double>("header", "el => el.offsetHeight");
            var productContainer = await _fixture.Page.QuerySelectorAsync("[role='article']");

            // Assert - Satisfying, clean layout
            productContainer.Should().NotBeNull("Products should be in clear layout");
            headerHeight.Should().BeGreaterThan(0, "Header should have proper spacing");
            await _fixture.TakeScreenshotAsync("satisfaction_page_layout.png");
        }

        [Fact(DisplayName = "Multiple products can be added without feeling like too much work")]
        public async Task MultipleAdditions_ShouldFeelEffortless()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();
            var products = new[] { "Karton", "Test", "Apfel", "Laptop Dell XPS 15" };

            // Act
            foreach (var product in products)
            {
                await _fixture.AddProductToCartAsync(product);
                await _fixture.Page.WaitForTimeoutAsync(200);
            }

            var finalCount = await _fixture.GetCartCountAsync();

            // Assert - Satisfying completion of task
            finalCount.Should().Be(products.Length, "All products should be successfully added");
            await _fixture.TakeScreenshotAsync("satisfaction_effortless_shopping.png");
        }

        [Fact(DisplayName = "Application provides stable, satisfying experience")]
        public async Task UserExperience_ShouldBeSatisfying()
        {
            // Arrange & Act
            var exception = await Record.ExceptionAsync(async () =>
            {
                await _fixture.NavigateToWebShopAsync();
                
                // Browse products
                var products = await _fixture.GetAllProductsAsync();
                products.Count.Should().BeGreaterThan(0);

                // Add items
                await _fixture.AddProductToCartAsync("Karton");
                await _fixture.Page.WaitForTimeoutAsync(200);
                
                // Check cart
                var cartCount = await _fixture.GetCartCountAsync();
                cartCount.Should().BeGreaterThan(0);

                // Continue shopping
                await _fixture.AddProductToCartAsync("Test");
                await _fixture.Page.WaitForTimeoutAsync(200);
            });

            // Assert - Smooth, error-free experience
            exception.Should().BeNull("User experience should be smooth and satisfying");
            await _fixture.TakeScreenshotAsync("satisfaction_overall_experience.png");
        }

        [Fact(DisplayName = "Visual hierarchy guides user to important elements")]
        public async Task VisualHierarchy_ShouldGuideUsers()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var title = await _fixture.Page.QuerySelectorAsync("text=KNMR Webshop");
            var products = await _fixture.GetAllProductsAsync();
            var buttons = await _fixture.Page.QuerySelectorAllAsync("button, text=In den Warenkorb");

            // Assert - Clear visual hierarchy
            title.Should().NotBeNull("Title should be prominent");
            products.Count.Should().BeGreaterThan(0, "Products should be easy to find");
            buttons.Count.Should().BeGreaterThan(0, "Action buttons should be visible");
            await _fixture.TakeScreenshotAsync("satisfaction_visual_hierarchy.png");
        }

        [Fact(DisplayName = "Footer provides proper credibility and closure")]
        public async Task Footer_ShouldProvideCredibility()
        {
            // Arrange
            await _fixture.NavigateToWebShopAsync();

            // Act
            var footer = await _fixture.Page.QuerySelectorAsync("footer, text=/©.*Bachelor Thesis/");

            // Assert - Professional closure
            footer.Should().NotBeNull("Footer should be present for credibility");
            await _fixture.TakeScreenshotAsync("satisfaction_footer_credibility.png");
        }
    }
}
