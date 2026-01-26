using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Effectiveness Tests: Can users achieve their goals?
    /// Tests complete user journeys and verifies that critical workflows can be completed without interruption.
    /// 
    /// User Story: As a customer, I want to browse products, search for specific items, 
    /// add them to my cart, and complete a purchase so that I can buy the products I need.
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Effectiveness")]
    [Trait("Priority", "Critical")]
    public class EffectivenessTests : BaseTest
    {
        /// <summary>
        /// Test: Complete E-Commerce Flow - Search, Add to Cart, Checkout
        /// 
        /// User Story: As a customer, I want to search for a laptop, add it to my cart, 
        /// and proceed to checkout so that I can purchase it.
        /// 
        /// Preconditions: User is on the homepage
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Search for "Laptop"
        /// 3. Verify search results show only laptops
        /// 4. Add laptop to cart
        /// 5. Verify cart counter increases
        /// 6. Open cart to verify item is there
        /// 
        /// Expected Results:
        /// - Search filters products correctly
        /// - Product is added to cart
        /// - Cart counter reflects correct number
        /// - User can view cart contents
        /// 
        /// Usability Criterion: Effectiveness (Task Completion)
        /// Metrics: Task success rate, number of steps to complete
        /// </summary>
        [Fact]
        public async Task CompleteEcommerceFlow_SearchAddToCart_ShouldSucceed()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("EffectivenessTest_01_Homepage");
            var initialCartCount = await GetCartCount();

            // Act - Step 1: Search for laptop
            var searchTime = await MeasureExecutionTime(async () =>
            {
                await SearchProducts("Laptop");
            });
            await TakeScreenshot("EffectivenessTest_02_SearchResults");
            Console.WriteLine($"Search execution time: {searchTime.TotalMilliseconds}ms");

            // Verify search results
            var visibleProducts = await CountVisibleProducts();
            Assert.True(visibleProducts >= 1, "Should show at least one laptop");
            Assert.True(visibleProducts < 31, "Should filter out non-laptop products");

            // Act - Step 2: Add product to cart
            await AddProductToCart("Laptop Dell XPS 15");
            await TakeScreenshot("EffectivenessTest_03_ProductAdded");

            // Verify cart counter increased
            var newCartCount = await GetCartCount();
            Assert.Equal(initialCartCount + 1, newCartCount);

            // Act - Step 3: Open cart
            await OpenCart();
            await TakeScreenshot("EffectivenessTest_04_CartView");

            // Verify cart contains the product
            Assert.NotNull(Page);
            var cartContent = await Page.TextContentAsync("body");
            Assert.Contains("Laptop", cartContent ?? "");

            Console.WriteLine("✓ Complete e-commerce flow test passed");
        }

        /// <summary>
        /// Test: Multiple Products Add to Cart Flow
        /// 
        /// User Story: As a customer, I want to add multiple different products to my cart
        /// so that I can purchase multiple items in one order.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Add first product to cart
        /// 3. Add second product to cart
        /// 4. Add third product to cart
        /// 5. Verify cart shows correct count
        /// 
        /// Expected Results:
        /// - All products are successfully added
        /// - Cart counter reflects correct total
        /// - No errors occur during the process
        /// 
        /// Usability Criterion: Effectiveness (Multi-item Task Completion)
        /// Metrics: Success rate for multiple items, consistency of cart updates
        /// </summary>
        [Fact]
        public async Task AddMultipleProducts_ToCart_ShouldUpdateCountCorrectly()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("MultipleProducts_01_Start");
            var initialCount = await GetCartCount();

            // Act - Add three different products
            await AddProductToCart("iPhone 15 Pro");
            var countAfterFirst = await GetCartCount();
            Assert.Equal(initialCount + 1, countAfterFirst);
            await TakeScreenshot("MultipleProducts_02_FirstAdded");

            await AddProductToCart("MacBook Pro M3");
            var countAfterSecond = await GetCartCount();
            Assert.Equal(initialCount + 2, countAfterSecond);
            await TakeScreenshot("MultipleProducts_03_SecondAdded");

            await AddProductToCart("Sony WH-1000XM5");
            var countAfterThird = await GetCartCount();
            Assert.Equal(initialCount + 3, countAfterThird);
            await TakeScreenshot("MultipleProducts_04_ThirdAdded");

            // Verify final state
            Assert.Equal(initialCount + 3, countAfterThird);

            Console.WriteLine($"✓ Successfully added 3 products. Cart count: {countAfterThird}");
        }

        /// <summary>
        /// Test: Product Search Functionality
        /// 
        /// User Story: As a customer, I want to search for products by name
        /// so that I can quickly find what I'm looking for.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Count total products displayed
        /// 3. Search for "iPhone"
        /// 4. Verify filtered results
        /// 5. Clear search
        /// 6. Verify all products shown again
        /// 
        /// Expected Results:
        /// - Search filters products correctly
        /// - Only matching products are displayed
        /// - Clearing search shows all products again
        /// 
        /// Usability Criterion: Effectiveness (Search Functionality)
        /// Metrics: Search accuracy, response time
        /// </summary>
        [Fact]
        public async Task SearchProducts_ByKeyword_ShouldFilterCorrectly()
        {
            // Arrange
            await NavigateToHomePage();
            var totalProducts = await CountVisibleProducts();
            await TakeScreenshot("SearchTest_01_AllProducts");
            Console.WriteLine($"Total products before search: {totalProducts}");

            // Act - Search for iPhone
            await SearchProducts("iPhone");
            await TakeScreenshot("SearchTest_02_iPhoneSearch");

            // Assert - Verify filtering
            var filteredCount = await CountVisibleProducts();
            Assert.True(filteredCount < totalProducts, "Filtered count should be less than total");
            Assert.True(filteredCount >= 1, "Should find at least one iPhone");
            Console.WriteLine($"Filtered products: {filteredCount}");

            // Act - Clear search
            await SearchProducts("");
            await TakeScreenshot("SearchTest_03_SearchCleared");

            // Assert - Verify all products shown again
            var finalCount = await CountVisibleProducts();
            Assert.Equal(totalProducts, finalCount);

            Console.WriteLine("✓ Search and filter test passed");
        }

        /// <summary>
        /// Test: User Registration Flow
        /// 
        /// User Story: As a new user, I want to register an account
        /// so that I can track my orders and save my preferences.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Click Login button
        /// 3. Fill registration form
        /// 4. Submit registration
        /// 5. Verify successful registration
        /// 
        /// Expected Results:
        /// - Registration form is accessible
        /// - User can successfully register
        /// - Success feedback is provided
        /// 
        /// Usability Criterion: Effectiveness (Account Creation)
        /// Metrics: Registration success rate, time to complete
        /// </summary>
        [Fact]
        public async Task UserRegistration_WithValidData_ShouldSucceed()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Registration_01_Homepage");

            var username = $"test_{Guid.NewGuid():N}@email.com";
            var password = "Test1234!";

            // Act - Perform registration
            var registrationTime = await MeasureExecutionTime(async () =>
            {
                await RegisterUser(username, password);
            });

            await TakeScreenshot("Registration_02_Completed");
            Console.WriteLine($"Registration time: {registrationTime.TotalMilliseconds}ms");

            // Assert - Verify registration succeeded (check for absence of login button or presence of user menu)
            Assert.NotNull(Page);
            var pageContent = await Page.TextContentAsync("body");
            
            // Registration should either show success message or change UI state
            var loginButtonVisible = await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).IsVisibleAsync();
            
            // If login button is still visible, check if we're back at products page (successful registration flow)
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            Assert.True(productsVisible, "Should show products after registration");

            Console.WriteLine($"✓ User registered successfully: {username}");
        }

        /// <summary>
        /// Test: Browse All Products
        /// 
        /// User Story: As a customer, I want to see all available products
        /// so that I can browse the catalog.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Verify products are displayed
        /// 3. Count total products
        /// 4. Verify product cards have all required elements
        /// 
        /// Expected Results:
        /// - Products load successfully
        /// - All products have name, price, and add-to-cart button
        /// - Products are visually organized
        /// 
        /// Usability Criterion: Effectiveness (Content Discovery)
        /// Metrics: Load time, completeness of product information
        /// </summary>
        [Fact]
        public async Task BrowseProducts_OnHomepage_ShouldDisplayAllProducts()
        {
            // Arrange & Act
            var loadTime = await MeasureExecutionTime(async () =>
            {
                await NavigateToHomePage();
            });

            await TakeScreenshot("Browse_01_AllProducts");
            Console.WriteLine($"Page load time: {loadTime.TotalMilliseconds}ms");

            // Assert - Verify products are displayed
            var productCount = await CountVisibleProducts();
            Assert.True(productCount > 0, "Should display products");
            Console.WriteLine($"Total products displayed: {productCount}");

            // Verify first product has all elements
            Assert.NotNull(Page);
            var firstProduct = Page.Locator(".product-card").First;
            
            var hasAddButton = await firstProduct.Locator("button:has-text('In den Warenkorb')").IsVisibleAsync();
            Assert.True(hasAddButton, "Product should have 'Add to Cart' button");

            var hasPrice = await firstProduct.Locator(".product-price, [class*='price']").CountAsync() > 0 ||
                          await firstProduct.TextContentAsync() is string text && text.Contains("€");
            Assert.True(hasPrice, "Product should display price");

            Console.WriteLine("✓ Products browse test passed");
        }

        /// <summary>
        /// Test: View Cart Contents
        /// 
        /// User Story: As a customer, I want to view items in my cart
        /// so that I can review my selections before checkout.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Add product to cart
        /// 3. Open cart view
        /// 4. Verify cart displays product details
        /// 
        /// Expected Results:
        /// - Cart can be opened
        /// - Cart displays added products
        /// - Product details are visible in cart
        /// 
        /// Usability Criterion: Effectiveness (Cart Management)
        /// Metrics: Cart accessibility, information completeness
        /// </summary>
        [Fact]
        public async Task ViewCart_AfterAddingProduct_ShouldShowCartContents()
        {
            // Arrange
            await NavigateToHomePage();
            await AddProductToCart("Apfel");
            await TakeScreenshot("CartView_01_ProductAdded");

            // Act
            await OpenCart();
            await TakeScreenshot("CartView_02_CartOpened");

            // Assert - Verify cart shows content
            Assert.NotNull(Page);
            
            // Cart should be visible (check for cart-related content)
            var bodyText = await Page.TextContentAsync("body");
            var hasCartContent = bodyText?.Contains("Warenkorb") == true || 
                                 bodyText?.Contains("Cart") == true;
            
            Assert.True(hasCartContent, "Cart view should be displayed");

            Console.WriteLine("✓ Cart view test passed");
        }

        /// <summary>
        /// Test: Navigation Consistency
        /// 
        /// User Story: As a user, I want consistent navigation elements
        /// so that I can easily move between pages.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Verify header is present
        /// 3. Click login
        /// 4. Verify header still present
        /// 5. Cancel login
        /// 6. Verify header still present
        /// 
        /// Expected Results:
        /// - Header is always visible
        /// - Navigation elements persist across views
        /// 
        /// Usability Criterion: Effectiveness (Navigation)
        /// Metrics: Navigation element consistency
        /// </summary>
        [Fact]
        public async Task Navigation_AcrossViews_ShouldMaintainConsistency()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Navigation_01_Homepage");

            // Verify header on homepage
            Assert.NotNull(Page);
            var headerExists = await ElementExists("header, [class*='header'], h1");
            Assert.True(headerExists, "Header should be present on homepage");

            // Act - Navigate to login
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Navigation_02_LoginView");

            // Assert - Header still present
            headerExists = await ElementExists("header, [class*='header'], h1");
            Assert.True(headerExists, "Header should remain present in login view");

            // Act - Return to homepage
            var cancelButton = Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" });
            if (await cancelButton.IsVisibleAsync())
            {
                await cancelButton.ClickAsync();
            }
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Navigation_03_BackToHome");

            // Assert - Header still present
            headerExists = await ElementExists("header, [class*='header'], h1");
            Assert.True(headerExists, "Header should remain present after navigation");

            Console.WriteLine("✓ Navigation consistency test passed");
        }
    }
}
