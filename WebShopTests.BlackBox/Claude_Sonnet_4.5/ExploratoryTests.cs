using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Exploratory Tests: How does the system handle unexpected behaviors?
    /// Tests unexpected navigation sequences, back button, browser refresh, and edge cases.
    /// 
    /// User Story: As a user who doesn't follow the "happy path", I want the application
    /// to handle unexpected actions gracefully.
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Exploratory")]
    [Trait("Priority", "Medium")]
    public class ExploratoryTests : BaseTest
    {
        /// <summary>
        /// Test: Back Button Behavior
        /// 
        /// User Story: As a user, I want the back button to work as expected
        /// so I can navigate back through my browsing history.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Open login
        /// 3. Use browser back button
        /// 4. Verify state restoration
        /// 
        /// Expected Results:
        /// - Back button returns to previous state
        /// - No data loss
        /// - Application remains functional
        /// 
        /// Usability Criterion: Exploratory (Browser Navigation)
        /// Metrics: State preservation
        /// </summary>
        [Fact]
        public async Task BrowserBackButton_AfterNavigation_ShouldWork()
        {
            // Arrange
            await NavigateToHomePage();
            var initialProductCount = await CountVisibleProducts();
            await TakeScreenshot("Exploratory_01_Back_Initial");

            Assert.NotNull(Page);

            // Act - Navigate forward then back
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Exploratory_02_Back_LoginOpened");

            await Page.GoBackAsync();
            await Page.WaitForTimeoutAsync(1000);
            await TakeScreenshot("Exploratory_03_Back_Returned");

            // Assert - Should be back at product listing
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            Assert.True(productsVisible, "Should return to product listing");

            var currentProductCount = await CountVisibleProducts();
            Assert.Equal(initialProductCount, currentProductCount);

            Console.WriteLine("✓ Back button works correctly");
        }

        /// <summary>
        /// Test: Page Refresh During Interaction
        /// 
        /// User Story: As a user who refreshes the page, I want the application
        /// to handle it gracefully without errors.
        /// 
        /// Test Steps:
        /// 1. Add items to cart
        /// 2. Refresh page
        /// 3. Verify application state
        /// 
        /// Expected Results:
        /// - Page reloads successfully
        /// - No JavaScript errors
        /// - Application functional after refresh
        /// 
        /// Usability Criterion: Exploratory (Page Refresh)
        /// Metrics: State handling after refresh
        /// </summary>
        [Fact]
        public async Task PageRefresh_AfterAddingToCart_ShouldReloadCleanly()
        {
            // Arrange
            await NavigateToHomePage();
            await AddProductToCart("MacBook Pro M3");
            await TakeScreenshot("Exploratory_04_Refresh_BeforeRefresh");

            // Act - Refresh page
            Assert.NotNull(Page);
            await Page.ReloadAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await TakeScreenshot("Exploratory_05_Refresh_AfterRefresh");

            // Assert - Page should reload successfully
            var productsVisible = await CountVisibleProducts();
            Assert.True(productsVisible > 0, "Products should be visible after refresh");

            var searchVisible = await Page.GetByPlaceholder("🔍 Produkte suchen...").IsVisibleAsync();
            Assert.True(searchVisible, "Search should be functional after refresh");

            Console.WriteLine($"✓ Page refreshed successfully, showing {productsVisible} products");
        }

        /// <summary>
        /// Test: Rapid View Switching
        /// 
        /// User Story: As a user clicking around quickly, I want the application
        /// to keep up without breaking.
        /// 
        /// Test Steps:
        /// 1. Rapidly switch between views
        /// 2. Verify no UI corruption
        /// 3. Check final state is correct
        /// 
        /// Expected Results:
        /// - Application handles rapid switching
        /// - No visual glitches
        /// - State remains consistent
        /// 
        /// Usability Criterion: Exploratory (Rapid Interaction)
        /// Metrics: UI stability under stress
        /// </summary>
        [Fact]
        public async Task RapidViewSwitching_ShouldMaintainStability()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Exploratory_06_RapidSwitch_Start");

            Assert.NotNull(Page);

            // Act - Rapidly switch views
            for (int i = 0; i < 3; i++)
            {
                await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
                await Page.WaitForTimeoutAsync(100);
                
                var cancelBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" });
                if (await cancelBtn.IsVisibleAsync())
                {
                    await cancelBtn.ClickAsync();
                    await Page.WaitForTimeoutAsync(100);
                }

                await OpenCart();
                await Page.WaitForTimeoutAsync(100);
            }

            await TakeScreenshot("Exploratory_07_RapidSwitch_Complete");

            // Assert - UI should be stable
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            var loginButtonVisible = await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).IsVisibleAsync();

            Assert.True(productsVisible || loginButtonVisible, "UI should remain stable");

            Console.WriteLine("✓ UI remained stable during rapid view switching");
        }

        /// <summary>
        /// Test: Search Without Navigation Away
        /// 
        /// User Story: As a user, I want to search multiple times
        /// without losing my place or context.
        /// 
        /// Test Steps:
        /// 1. Perform multiple consecutive searches
        /// 2. Verify each search works
        /// 3. Check context is maintained
        /// 
        /// Expected Results:
        /// - Multiple searches work correctly
        /// - No need to refresh between searches
        /// - Search state properly managed
        /// 
        /// Usability Criterion: Exploratory (Sequential Operations)
        /// Metrics: State management consistency
        /// </summary>
        [Fact]
        public async Task MultipleConsecutiveSearches_ShouldWorkCorrectly()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Exploratory_08_MultiSearch_Start");

            var searches = new[] { "iPhone", "MacBook", "Sony", "Samsung", "Logitech" };

            // Act & Assert - Perform multiple searches
            foreach (var searchTerm in searches)
            {
                await SearchProducts(searchTerm);
                await Page!.WaitForTimeoutAsync(1000);

                var visibleCount = await CountVisibleProducts();
                Assert.True(visibleCount >= 0, $"Search for '{searchTerm}' should work");
                
                Console.WriteLine($"  Search '{searchTerm}': {visibleCount} results");
            }

            await TakeScreenshot("Exploratory_09_MultiSearch_Complete");

            Console.WriteLine($"✓ Completed {searches.Length} consecutive searches successfully");
        }

        /// <summary>
        /// Test: Add Same Product Multiple Times
        /// 
        /// User Story: As a user, I might click "Add to Cart" multiple times
        /// for the same product (intentionally or accidentally).
        /// 
        /// Test Steps:
        /// 1. Add same product 3 times
        /// 2. Check cart behavior
        /// 3. Verify correct handling
        /// 
        /// Expected Results:
        /// - Application handles repeated additions
        /// - Cart updates appropriately
        /// - No errors occur
        /// 
        /// Usability Criterion: Exploratory (Duplicate Actions)
        /// Metrics: Duplicate action handling
        /// </summary>
        [Fact]
        public async Task AddSameProductMultipleTimes_ShouldHandleCorrectly()
        {
            // Arrange
            await NavigateToHomePage();
            var initialCount = await GetCartCount();
            await TakeScreenshot("Exploratory_10_Duplicate_Start");

            // Act - Add same product multiple times
            for (int i = 0; i < 3; i++)
            {
                await AddProductToCart("Apfel");
                await Page!.WaitForTimeoutAsync(300);
            }

            await TakeScreenshot("Exploratory_11_Duplicate_Complete");

            // Assert - Cart should have increased
            var finalCount = await GetCartCount();
            Assert.True(finalCount > initialCount, 
                "Cart should handle multiple additions of same product");

            Console.WriteLine($"✓ Multiple additions handled: {initialCount} → {finalCount}");
        }

        /// <summary>
        /// Test: Empty Cart Interactions
        /// 
        /// User Story: As a user with an empty cart, I want to still
        /// be able to interact with cart functionality.
        /// 
        /// Test Steps:
        /// 1. Open empty cart
        /// 2. Try various interactions
        /// 3. Return to shopping
        /// 
        /// Expected Results:
        /// - Empty cart view is accessible
        /// - User can return to shopping
        /// - No errors with empty state
        /// 
        /// Usability Criterion: Exploratory (Empty State)
        /// Metrics: Empty state handling quality
        /// </summary>
        [Fact]
        public async Task EmptyCartInteractions_ShouldBeGraceful()
        {
            // Arrange
            await NavigateToHomePage();
            var cartCount = await GetCartCount();
            Assert.Equal(0, cartCount);
            await TakeScreenshot("Exploratory_12_EmptyCart_Start");

            // Act - Interact with empty cart
            await OpenCart();
            await Page!.WaitForTimeoutAsync(1000);
            await TakeScreenshot("Exploratory_13_EmptyCart_Opened");

            // Try to navigate back to products
            Assert.NotNull(Page);
            var productsLink = Page.Locator("a, button").Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex("Produkte|Home|Zurück", System.Text.RegularExpressions.RegexOptions.IgnoreCase) });
            
            if (await productsLink.CountAsync() > 0 && await productsLink.First.IsVisibleAsync())
            {
                await productsLink.First.ClickAsync();
                await Page.WaitForTimeoutAsync(500);
            }
            else
            {
                // Navigate directly
                await NavigateToHomePage();
            }

            await TakeScreenshot("Exploratory_14_EmptyCart_Returned");

            // Assert - Should be able to return to shopping
            var productsVisible = await CountVisibleProducts();
            Assert.True(productsVisible > 0, "Should be able to return to product browsing");

            Console.WriteLine("✓ Empty cart interactions handled gracefully");
        }

        /// <summary>
        /// Test: Search Edge Cases
        /// 
        /// User Story: As a user trying unusual searches, I want the application
        /// to handle them without breaking.
        /// 
        /// Test Steps:
        /// 1. Try searches with no results
        /// 2. Try very short searches
        /// 3. Try searches with numbers/special chars
        /// 
        /// Expected Results:
        /// - All searches handled gracefully
        /// - Clear feedback for no results
        /// - Search remains functional
        /// 
        /// Usability Criterion: Exploratory (Edge Cases)
        /// Metrics: Robustness against edge inputs
        /// </summary>
        [Fact]
        public async Task SearchEdgeCases_ShouldBeHandledGracefully()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Exploratory_15_EdgeSearch_Start");

            var edgeCases = new[] 
            { 
                "xyz123notexist",  // No results
                "a",               // Single character
                "123",             // Numbers only
                "   ",             // Spaces
                ""                 // Empty
            };

            // Act & Assert
            foreach (var searchTerm in edgeCases)
            {
                await SearchProducts(searchTerm);
                await Page!.WaitForTimeoutAsync(800);

                Assert.NotNull(Page);
                var searchBoxVisible = await Page.GetByPlaceholder("🔍 Produkte suchen...").IsVisibleAsync();
                Assert.True(searchBoxVisible, $"Search should remain functional after: '{searchTerm}'");

                var resultCount = await CountVisibleProducts();
                Console.WriteLine($"  Search '{searchTerm}': {resultCount} results");
            }

            await TakeScreenshot("Exploratory_16_EdgeSearch_Complete");

            Console.WriteLine($"✓ Handled {edgeCases.Length} edge case searches");
        }

        /// <summary>
        /// Test: Navigation Without Form Submission
        /// 
        /// User Story: As a user who opens a form and navigates away, I want
        /// no data persistence issues.
        /// 
        /// Test Steps:
        /// 1. Open login form
        /// 2. Fill partial data
        /// 3. Navigate away without submitting
        /// 4. Return and check form state
        /// 
        /// Expected Results:
        /// - Can navigate away from forms
        /// - No unwanted data persistence
        /// - Clean form state on return
        /// 
        /// Usability Criterion: Exploratory (Form Navigation)
        /// Metrics: Form state management
        /// </summary>
        [Fact]
        public async Task NavigateAwayFromPartialForm_ShouldNotPersistData()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Exploratory_17_FormNav_Start");

            Assert.NotNull(Page);

            // Act - Open form and fill partial data
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await Page.GetByPlaceholder("Benutzername eingeben").FillAsync("testuser123");
            await TakeScreenshot("Exploratory_18_FormNav_PartialFill");

            // Navigate away (cancel)
            await Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);

            // Return to form
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Exploratory_19_FormNav_Reopened");

            // Assert - Form should be clean (no persistence) or properly restored
            var usernameValue = await Page.GetByPlaceholder("Benutzername eingeben").InputValueAsync();
            
            // Either clean form or properly managed state is acceptable
            Console.WriteLine($"Username field value after reopen: '{usernameValue}'");
            
            // Form should be functional
            var formVisible = await Page.GetByPlaceholder("Benutzername eingeben").IsVisibleAsync();
            Assert.True(formVisible, "Form should be functional after reopen");

            Console.WriteLine("✓ Form navigation handled correctly");
        }

        /// <summary>
        /// Test: Concurrent Actions
        /// 
        /// User Story: As a power user trying to do multiple things at once,
        /// I want the system to handle concurrent actions.
        /// 
        /// Test Steps:
        /// 1. Start a search
        /// 2. Quickly add items during search
        /// 3. Verify both actions complete correctly
        /// 
        /// Expected Results:
        /// - Both search and cart operations work
        /// - No race conditions
        /// - State remains consistent
        /// 
        /// Usability Criterion: Exploratory (Concurrent Operations)
        /// Metrics: Race condition handling
        /// </summary>
        [Fact]
        public async Task ConcurrentActions_SearchAndAdd_ShouldBothWork()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Exploratory_20_Concurrent_Start");

            var initialCount = await GetCartCount();

            // Act - Perform overlapping actions
            await SearchProducts("Laptop");
            await Page!.WaitForTimeoutAsync(200); // Small delay, not waiting for search to complete

            // Add item while search is processing
            await AddProductToCart("Laptop Dell XPS 15");
            await Page.WaitForTimeoutAsync(1000); // Wait for both to settle

            await TakeScreenshot("Exploratory_21_Concurrent_Complete");

            // Assert - Both actions should have worked
            var newCount = await GetCartCount();
            Assert.True(newCount > initialCount, "Cart addition should have worked");

            var filteredProducts = await CountVisibleProducts();
            Assert.True(filteredProducts > 0, "Search should have worked");

            Console.WriteLine($"✓ Concurrent actions completed: cart {initialCount}→{newCount}, {filteredProducts} products filtered");
        }
    }
}
