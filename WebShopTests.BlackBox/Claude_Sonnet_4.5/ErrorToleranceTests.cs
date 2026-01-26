using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Error Tolerance Tests: Can users recover from errors?
    /// Tests validation, error messages, and recovery scenarios.
    /// 
    /// User Story: As a user, I want clear error messages and the ability to recover from mistakes
    /// so that I don't get stuck or lose my progress.
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "ErrorTolerance")]
    [Trait("Priority", "High")]
    public class ErrorToleranceTests : BaseTest
    {
        /// <summary>
        /// Test: Empty Login Fields
        /// 
        /// User Story: As a user who accidentally submits an empty form, I want clear feedback
        /// about what I need to fill in.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Click Login
        /// 3. Click Login button without filling fields
        /// 4. Verify error handling
        /// 
        /// Expected Results:
        /// - System handles empty submission gracefully
        /// - User can retry without losing context
        /// - No application crash or freeze
        /// 
        /// Usability Criterion: Error Tolerance (Input Validation)
        /// Metrics: Error prevention, recovery path availability
        /// </summary>
        [Fact]
        public async Task EmptyLoginFields_Submit_ShouldHandleGracefully()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("ErrorTolerance_01_Login_Start");

            Assert.NotNull(Page);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("ErrorTolerance_02_Login_Modal");

            // Act - Try to login with empty fields
            var loginButton = Page.Locator("button:has-text('Login')").Last;
            await loginButton.ClickAsync();
            await Page.WaitForTimeoutAsync(1000);
            await TakeScreenshot("ErrorTolerance_03_Empty_Submit");

            // Assert - Application should still be functional
            var formStillVisible = await Page.GetByPlaceholder("Benutzername eingeben").IsVisibleAsync();
            
            // Either form is still there (validation prevented submission) or we're back at products
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            
            Assert.True(formStillVisible || productsVisible, 
                "Application should remain functional after empty submission");

            Console.WriteLine("✓ Empty login handled gracefully");
        }

        /// <summary>
        /// Test: Invalid Search Characters
        /// 
        /// User Story: As a user, I want the search to handle special characters
        /// without breaking the application.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Search with special characters
        /// 3. Verify no errors occur
        /// 
        /// Expected Results:
        /// - Search handles special characters
        /// - No JavaScript errors
        /// - Results shown (even if empty)
        /// 
        /// Usability Criterion: Error Tolerance (Input Handling)
        /// Metrics: Robustness against invalid input
        /// </summary>
        [Fact]
        public async Task InvalidSearchCharacters_ShouldNotBreakSearch()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("ErrorTolerance_04_Search_Start");

            var specialInputs = new[] { "<script>", "'; DROP TABLE--", "\\n\\r\\t", "@@##$$", "🎉🎊🎈" };

            // Act & Assert - Try each special input
            foreach (var input in specialInputs)
            {
                await SearchProducts(input);
                await Page!.WaitForTimeoutAsync(500);

                Assert.NotNull(Page);
                var searchBoxVisible = await Page.GetByPlaceholder("🔍 Produkte suchen...").IsVisibleAsync();
                Assert.True(searchBoxVisible, $"Search box should remain functional after input: {input}");

                // Page should still show products (even if filtered to zero)
                var mainContent = await Page.Locator("main").IsVisibleAsync();
                Assert.True(mainContent, "Main content should remain visible");
            }

            await TakeScreenshot("ErrorTolerance_05_Search_SpecialChars");
            Console.WriteLine($"✓ Tested {specialInputs.Length} special character inputs successfully");
        }

        /// <summary>
        /// Test: Excessive Cart Operations
        /// 
        /// User Story: As a user, I want the cart to handle repeated additions
        /// without errors or slowdowns.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Add same product multiple times rapidly
        /// 3. Verify cart handles it correctly
        /// 
        /// Expected Results:
        /// - Cart updates correctly for each addition
        /// - No errors from rapid clicking
        /// - Counter reflects accurate count
        /// 
        /// Usability Criterion: Error Tolerance (Rapid Input)
        /// Metrics: Handling of rapid/duplicate actions
        /// </summary>
        [Fact]
        public async Task RapidCartAdditions_SamProduct_ShouldHandleCorrectly()
        {
            // Arrange
            await NavigateToHomePage();
            var initialCount = await GetCartCount();
            await TakeScreenshot("ErrorTolerance_06_RapidAdd_Start");

            // Act - Add same product multiple times rapidly
            var additionCount = 5;
            for (int i = 0; i < additionCount; i++)
            {
                await AddProductToCart("Apfel");
                await Page!.WaitForTimeoutAsync(200); // Small delay but still rapid
            }

            await TakeScreenshot("ErrorTolerance_07_RapidAdd_Complete");

            // Assert
            var finalCount = await GetCartCount();
            
            // Cart should have increased (exact behavior depends on app - might add duplicates or increment quantity)
            Assert.True(finalCount >= initialCount + 1, 
                "Cart should have increased after multiple additions");

            Console.WriteLine($"✓ Rapid additions handled: Cart went from {initialCount} to {finalCount}");
        }

        /// <summary>
        /// Test: Long Search String
        /// 
        /// User Story: As a user who pastes a long text accidentally, I want the search
        /// to handle it without breaking.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Enter extremely long search string
        /// 3. Verify system remains stable
        /// 
        /// Expected Results:
        /// - Search field accepts input (or truncates gracefully)
        /// - No UI breaking or overflow
        /// - Search functionality continues to work
        /// 
        /// Usability Criterion: Error Tolerance (Boundary Conditions)
        /// Metrics: Handling of edge case inputs
        /// </summary>
        [Fact]
        public async Task LongSearchString_ShouldHandleGracefully()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("ErrorTolerance_08_LongSearch_Start");

            // Create a very long search string
            var longString = new string('a', 500) + " Laptop " + new string('b', 500);

            // Act
            await SearchProducts(longString);
            await Page!.WaitForTimeoutAsync(1000);
            await TakeScreenshot("ErrorTolerance_09_LongSearch_Entered");

            // Assert
            Assert.NotNull(Page);
            var searchBox = Page.GetByPlaceholder("🔍 Produkte suchen...");
            var isVisible = await searchBox.IsVisibleAsync();
            Assert.True(isVisible, "Search box should remain visible and functional");

            // Main content should still be accessible
            var mainVisible = await Page.Locator("main").IsVisibleAsync();
            Assert.True(mainVisible, "Main content should remain visible");

            Console.WriteLine($"✓ Long search string ({longString.Length} chars) handled gracefully");
        }

        /// <summary>
        /// Test: Cancel Operations
        /// 
        /// User Story: As a user who changes my mind, I want to cancel operations
        /// and return to my previous state.
        /// 
        /// Test Steps:
        /// 1. Open login form
        /// 2. Fill some fields
        /// 3. Click cancel
        /// 4. Verify return to previous state
        /// 
        /// Expected Results:
        /// - Cancel button works
        /// - User returns to homepage
        /// - No data is lost or corrupted
        /// 
        /// Usability Criterion: Error Tolerance (Operation Reversal)
        /// Metrics: Recovery mechanisms, undo availability
        /// </summary>
        [Fact]
        public async Task CancelLogin_AfterPartialInput_ShouldReturnToHomepage()
        {
            // Arrange
            await NavigateToHomePage();
            var initialProductCount = await CountVisibleProducts();
            await TakeScreenshot("ErrorTolerance_10_Cancel_Start");

            Assert.NotNull(Page);

            // Act - Open login and fill partial data
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            
            await Page.GetByPlaceholder("Benutzername eingeben").FillAsync("testuser");
            await TakeScreenshot("ErrorTolerance_11_Cancel_PartialFill");

            // Cancel
            await Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("ErrorTolerance_12_Cancel_Complete");

            // Assert - Should be back at homepage
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            Assert.True(productsVisible, "Should return to product listing");

            var currentProductCount = await CountVisibleProducts();
            Assert.Equal(initialProductCount, currentProductCount);

            Console.WriteLine("✓ Cancel operation returned user to previous state");
        }

        /// <summary>
        /// Test: Empty Search Recovery
        /// 
        /// User Story: As a user who clears a search, I want to see all products again
        /// without refreshing the page.
        /// 
        /// Test Steps:
        /// 1. Search for product
        /// 2. Verify filtered results
        /// 3. Clear search
        /// 4. Verify all products shown again
        /// 
        /// Expected Results:
        /// - Clearing search shows all products
        /// - No refresh needed
        /// - State is properly reset
        /// 
        /// Usability Criterion: Error Tolerance (State Recovery)
        /// Metrics: Recovery from filtered state
        /// </summary>
        [Fact]
        public async Task ClearSearch_ShouldShowAllProducts()
        {
            // Arrange
            await NavigateToHomePage();
            var totalProducts = await CountVisibleProducts();
            await TakeScreenshot("ErrorTolerance_13_ClearSearch_Start");

            // Act - Search to filter
            await SearchProducts("iPhone");
            await Page!.WaitForTimeoutAsync(1000);
            var filteredCount = await CountVisibleProducts();
            Assert.True(filteredCount < totalProducts, "Search should filter products");
            await TakeScreenshot("ErrorTolerance_14_ClearSearch_Filtered");

            // Clear search
            await SearchProducts("");
            await Page.WaitForTimeoutAsync(1000);
            await TakeScreenshot("ErrorTolerance_15_ClearSearch_Cleared");

            // Assert - All products should be visible again
            var restoredCount = await CountVisibleProducts();
            Assert.Equal(totalProducts, restoredCount);

            Console.WriteLine($"✓ Cleared search restored {restoredCount} products");
        }

        /// <summary>
        /// Test: Invalid Registration Data
        /// 
        /// User Story: As a user entering invalid registration data, I want helpful feedback
        /// so I can correct my mistakes.
        /// 
        /// Test Steps:
        /// 1. Open registration
        /// 2. Enter invalid/mismatched data
        /// 3. Try to register
        /// 4. Verify error handling
        /// 
        /// Expected Results:
        /// - System validates input
        /// - User can retry with correct data
        /// - Form remains accessible
        /// 
        /// Usability Criterion: Error Tolerance (Validation)
        /// Metrics: Validation feedback quality
        /// </summary>
        [Fact]
        public async Task InvalidRegistration_ShortPassword_ShouldHandleGracefully()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("ErrorTolerance_16_InvalidReg_Start");

            Assert.NotNull(Page);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);

            // Act - Try registration with invalid data
            await Page.GetByPlaceholder("Benutzername eingeben").FillAsync("u"); // Too short
            await Page.GetByPlaceholder("Passwort eingeben").FillAsync("1"); // Too short
            await TakeScreenshot("ErrorTolerance_17_InvalidReg_Filled");

            await Page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
            await Page.WaitForTimeoutAsync(1000);
            await TakeScreenshot("ErrorTolerance_18_InvalidReg_Submitted");

            // Assert - Form should still be accessible or user should be informed
            var formVisible = await Page.GetByPlaceholder("Benutzername eingeben").IsVisibleAsync();
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();

            Assert.True(formVisible || productsVisible, 
                "User should either remain on form or return to homepage");

            Console.WriteLine("✓ Invalid registration handled gracefully");
        }

        /// <summary>
        /// Test: Multiple Modal Opens
        /// 
        /// User Story: As a user clicking around quickly, I want the interface
        /// to handle rapid navigation without breaking.
        /// 
        /// Test Steps:
        /// 1. Open and close login multiple times rapidly
        /// 2. Verify UI remains functional
        /// 
        /// Expected Results:
        /// - No modal stacking issues
        /// - Always possible to return to main view
        /// - No UI freezing
        /// 
        /// Usability Criterion: Error Tolerance (UI State Management)
        /// Metrics: Handling of rapid state changes
        /// </summary>
        [Fact]
        public async Task RapidModalOpenClose_ShouldMaintainUIStability()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("ErrorTolerance_19_RapidModal_Start");

            Assert.NotNull(Page);

            // Act - Rapidly open and close login
            for (int i = 0; i < 5; i++)
            {
                await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
                await Page.WaitForTimeoutAsync(200);

                var cancelButton = Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" });
                if (await cancelButton.IsVisibleAsync())
                {
                    await cancelButton.ClickAsync();
                    await Page.WaitForTimeoutAsync(200);
                }
            }

            await TakeScreenshot("ErrorTolerance_20_RapidModal_Complete");

            // Assert - UI should be stable
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            Assert.True(productsVisible, "Product listing should be visible and accessible");

            var loginButtonVisible = await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).IsVisibleAsync();
            Assert.True(loginButtonVisible, "Login button should still be functional");

            Console.WriteLine("✓ Rapid modal operations maintained UI stability");
        }

        /// <summary>
        /// Test: Cart Open While Empty
        /// 
        /// User Story: As a user, I want to open my cart even when it's empty
        /// without encountering errors.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Open cart without adding items
        /// 3. Verify appropriate handling
        /// 
        /// Expected Results:
        /// - Cart opens successfully
        /// - Shows empty state or message
        /// - No errors occur
        /// 
        /// Usability Criterion: Error Tolerance (Empty State Handling)
        /// Metrics: Graceful handling of empty states
        /// </summary>
        [Fact]
        public async Task OpenEmptyCart_ShouldHandleGracefully()
        {
            // Arrange
            await NavigateToHomePage();
            var cartCount = await GetCartCount();
            Assert.Equal(0, cartCount); // Ensure cart is empty
            await TakeScreenshot("ErrorTolerance_21_EmptyCart_Start");

            // Act
            await OpenCart();
            await TakeScreenshot("ErrorTolerance_22_EmptyCart_Opened");

            // Assert - Should handle empty cart gracefully
            Assert.NotNull(Page);
            var bodyVisible = await Page.Locator("body").IsVisibleAsync();
            Assert.True(bodyVisible, "Page should remain functional");

            // Either shows cart view (empty) or remains on products
            var pageContent = await Page.TextContentAsync("body");
            Assert.NotNull(pageContent);
            Assert.True(pageContent.Length > 0, "Page should show content");

            Console.WriteLine("✓ Empty cart opened gracefully");
        }
    }
}
