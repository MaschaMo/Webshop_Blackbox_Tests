using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeHaiku45
{
    /// <summary>
    /// Shopping Cart and E-Commerce Flow Tests
    /// Tests add to cart, cart management, and checkout workflow
    /// Usability Heuristics: Effectiveness, Efficiency, Error Prevention
    /// </summary>
    [Collection("Browser collection")]
    public class WebshopECommerceFlowTests : IAsyncLifetime
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IPage _page;
        private readonly string _baseUrl = "http://localhost:5253/webshop.html";

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserLaunchOptions
            {
                Headless = false,
                SlowMo = 100
            });
            _page = await _browser.NewPageAsync();
            _page.SetDefaultTimeout(30000);
        }

        public async Task DisposeAsync()
        {
            await _browser?.CloseAsync();
            _playwright?.Dispose();
        }

        private async Task LoginUser()
        {
            // Helper method to login user before cart operations
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            var usernameInput = _page.GetByPlaceholder("Benutzername eingeben");
            await usernameInput.FillAsync("testuser_haiku45");

            var passwordInput = _page.GetByPlaceholder("Passwort eingeben");
            await passwordInput.FillAsync("TestPassword123!");

            var loginBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).First;
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Positive Scenario")]
        [Trait("Usability", "Effectiveness")]
        [Fact]
        public async Task TypicalEcommerceFlow_AddToCart_And_Checkout()
        {
            // Precondition: User is logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await LoginUser();

            // Step 1: User searches for a specific product
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("Laptop");
            await _page.WaitForTimeoutAsync(500);

            // Step 2: Verify search results show relevant product
            var productName = _page.Locator("text=Laptop Dell XPS 15");
            bool productVisible = await productName.IsVisibleAsync();
            Assert.True(productVisible, "Search results should show Laptop Dell XPS 15");

            // Step 3: Add product to cart
            var addToCartBtn = _page.Locator("button:has-text('In den Warenkorb')").First;
            await addToCartBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Product added to cart (cart count updates)
            var cartBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = new RegexPatternString("Warenkorb") });
            var cartText = await cartBtn.TextContentAsync();
            Assert.Contains("1", cartText, StringComparison.OrdinalIgnoreCase);

            // Metric: Take screenshot of successful cart addition
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "screenshots/product_added_to_cart.png",
                FullPage = true
            });
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Positive Scenario")]
        [Trait("Usability", "Efficiency")]
        [Fact]
        public async Task MultipleProductSearch_And_Comparison()
        {
            // Precondition: User is logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await LoginUser();

            // Step 1: Clear search and view all products
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("");
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Count initial product cards
            var productCards = _page.Locator("[class*='product-card'], [role='button']:has-text('In den Warenkorb')").Locator("..").Locator("..");
            var initialCount = await productCards.CountAsync();
            Assert.True(initialCount > 0, "Should display products");

            // Step 3: Add multiple different products
            var addButtons = _page.Locator("button:has-text('In den Warenkorb')");
            int buttonCount = await addButtons.CountAsync();
            
            for (int i = 0; i < Math.Min(3, buttonCount); i++)
            {
                await addButtons.Nth(i).ClickAsync();
                await _page.WaitForTimeoutAsync(200);
            }

            // Expected Result: Multiple products in cart
            var cartBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = new RegexPatternString("Warenkorb") });
            var cartText = await cartBtn.TextContentAsync();
            Assert.Contains("3", cartText, StringComparison.OrdinalIgnoreCase);

            // Metric: Efficiency test - time spent on task
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "screenshots/multiple_products_cart.png",
                FullPage = true
            });
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Error Prevention")]
        [Trait("Usability", "Error Prevention")]
        [Fact]
        public async Task AddToCart_NotLoggedIn_DisplaysErrorMessage()
        {
            // Precondition: User is NOT logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Try to add product without logging in
            var addToCartBtn = _page.Locator("button:has-text('In den Warenkorb')").First;
            await addToCartBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Error message displayed
            var errorMsg = _page.Locator("text=Bitte erst einloggen");
            bool errorDisplayed = await errorMsg.IsVisibleAsync();
            Assert.True(errorDisplayed, "Should display login required message");

            // Verify modal appears for login
            var loginModal = _page.Locator("text=Login / Registrierung");
            bool modalVisible = await loginModal.IsVisibleAsync();
            Assert.True(modalVisible, "Login modal should appear");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Positive Scenario")]
        [Trait("Usability", "Consistency")]
        [Fact]
        public async Task ProductSearch_CaseSensitivity_FindsProducts()
        {
            // Precondition: User is logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await LoginUser();

            // Step 1: Search with lowercase
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("apple");
            await _page.WaitForTimeoutAsync(500);

            // Step 2: Verify search result (case-insensitive)
            var productName = _page.Locator("text=Apfel");
            bool productFoundLowercase = await productName.IsVisibleAsync();

            // Step 3: Clear and search with uppercase
            await searchBox.FillAsync("");
            await _page.WaitForTimeoutAsync(300);
            await searchBox.FillAsync("APPLE");
            await _page.WaitForTimeoutAsync(500);

            // Step 4: Verify same search result
            bool productFoundUppercase = await productName.IsVisibleAsync();

            // Expected Result: Both searches find the product (case-insensitive)
            Assert.True(productFoundLowercase && productFoundUppercase, "Search should be case-insensitive");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Positive Scenario")]
        [Trait("Usability", "Satisfaction")]
        [Fact]
        public async Task ProductSearch_EmptyResult_ShowsNothingFound()
        {
            // Precondition: User is logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await LoginUser();

            // Step 1: Search for non-existent product
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("NonExistentProduct12345");
            await _page.WaitForTimeoutAsync(500);

            // Step 2: Verify no products are displayed
            var visibleProducts = _page.Locator("button:has-text('In den Warenkorb')");
            int count = await visibleProducts.CountAsync();

            // Expected Result: No products shown
            Assert.Equal(0, count);

            // Metric: Take screenshot showing empty search result
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "screenshots/empty_search_result.png",
                FullPage = true
            });
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Positive Scenario")]
        [Trait("Usability", "Effectiveness")]
        [Fact]
        public async Task ProductSearch_PartialMatch_FindsRelevantProducts()
        {
            // Precondition: User is logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await LoginUser();

            // Step 1: Search with partial term
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("Samsung");
            await _page.WaitForTimeoutAsync(500);

            // Step 2: Verify multiple products with "Samsung" are found
            var productLocator = _page.Locator("button:has-text('In den Warenkorb')");
            int count = await productLocator.CountAsync();

            // Expected Result: Multiple matching products found
            Assert.True(count > 0, "Partial search should find matching products");

            // Metric: Verify visual display of search results
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "screenshots/partial_search_results.png",
                FullPage = true
            });
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Positive Scenario")]
        [Trait("Usability", "Efficiency")]
        [Fact]
        public async Task ClearSearch_ShowsAllProducts()
        {
            // Precondition: User is logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await LoginUser();

            // Step 1: Initial product count
            var productButtons = _page.Locator("button:has-text('In den Warenkorb')");
            int initialCount = await productButtons.CountAsync();

            // Step 2: Search for specific product
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("Laptop");
            await _page.WaitForTimeoutAsync(500);

            int filteredCount = await productButtons.CountAsync();
            Assert.True(filteredCount < initialCount, "Filtered count should be less than initial");

            // Step 3: Clear search
            await searchBox.FillAsync("");
            await _page.WaitForTimeoutAsync(500);

            // Step 4: Verify all products are back
            int finalCount = await productButtons.CountAsync();

            // Expected Result: All products shown again
            Assert.Equal(initialCount, finalCount);
        }
    }
}
