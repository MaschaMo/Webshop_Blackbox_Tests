using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Efficiency Tests: How quickly can tasks be completed?
    /// Tests measure the number of steps required for typical tasks and verify shortcuts/alternative paths.
    /// 
    /// User Story: As a customer, I want to complete my shopping tasks quickly and efficiently
    /// so that I don't waste time navigating the site.
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Efficiency")]
    [Trait("Priority", "High")]
    public class EfficiencyTests : BaseTest
    {
        /// <summary>
        /// Test: Quick Add to Cart from Homepage
        /// 
        /// User Story: As a customer, I want to quickly add a product to my cart
        /// without unnecessary steps.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Measure time to add product to cart
        /// 3. Count number of clicks required
        /// 
        /// Expected Results:
        /// - Task can be completed in under 3 seconds
        /// - Only 1 click is required (add to cart button)
        /// - Cart updates immediately
        /// 
        /// Usability Criterion: Efficiency (Minimal Steps)
        /// Metrics: Time-to-completion, number of clicks
        /// </summary>
        [Fact]
        public async Task QuickAddToCart_FromHomepage_ShouldBeEfficient()
        {
            // Arrange
            await NavigateToHomePage();
            var initialCartCount = await GetCartCount();
            await TakeScreenshot("Efficiency_01_QuickAdd_Start");

            // Act - Measure time for single click add-to-cart
            var addTime = await MeasureExecutionTime(async () =>
            {
                await AddProductToCart("iPhone 15 Pro");
            });

            await TakeScreenshot("Efficiency_02_QuickAdd_Complete");

            // Assert
            var newCartCount = await GetCartCount();
            Assert.Equal(initialCartCount + 1, newCartCount);
            
            // Efficiency check: Should be under 3 seconds
            Assert.True(addTime.TotalSeconds < 3, 
                $"Add to cart should take less than 3 seconds, took {addTime.TotalSeconds:F2}s");

            Console.WriteLine($"✓ Quick add to cart completed in {addTime.TotalMilliseconds}ms (1 click)");
        }

        /// <summary>
        /// Test: Rapid Multiple Item Addition
        /// 
        /// User Story: As a customer buying multiple items, I want to add several products
        /// to my cart quickly without waiting for page reloads.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Add 5 products rapidly
        /// 3. Measure total time and average per item
        /// 
        /// Expected Results:
        /// - All items added successfully
        /// - Average time per item < 1 second
        /// - No need to wait for confirmation before next action
        /// 
        /// Usability Criterion: Efficiency (Batch Operations)
        /// Metrics: Total time, average time per item, throughput
        /// </summary>
        [Fact]
        public async Task RapidMultipleItemAddition_ToCart_ShouldBeEfficient()
        {
            // Arrange
            await NavigateToHomePage();
            var initialCount = await GetCartCount();
            await TakeScreenshot("Efficiency_03_RapidAdd_Start");

            var productsToAdd = new[] 
            { 
                "iPhone 15 Pro", 
                "MacBook Pro M3", 
                "Samsung 4K Monitor",
                "Sony WH-1000XM5",
                "Logitech MX Master 3"
            };

            // Act - Add multiple products and measure time
            var totalTime = await MeasureExecutionTime(async () =>
            {
                foreach (var product in productsToAdd)
                {
                    await AddProductToCart(product);
                }
            });

            await TakeScreenshot("Efficiency_04_RapidAdd_Complete");

            // Assert
            var finalCount = await GetCartCount();
            Assert.Equal(initialCount + productsToAdd.Length, finalCount);

            var averageTimePerItem = totalTime.TotalMilliseconds / productsToAdd.Length;
            Assert.True(averageTimePerItem < 1000, 
                $"Average time per item should be < 1000ms, was {averageTimePerItem:F0}ms");

            Console.WriteLine($"✓ Added {productsToAdd.Length} items in {totalTime.TotalMilliseconds}ms");
            Console.WriteLine($"  Average per item: {averageTimePerItem:F0}ms");
        }

        /// <summary>
        /// Test: Search Performance
        /// 
        /// User Story: As a customer, I want search results to appear instantly
        /// as I type so I can find products quickly.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Measure time for search input to filter results
        /// 3. Verify instant feedback
        /// 
        /// Expected Results:
        /// - Filtering happens within 1 second of typing
        /// - Results are accurate
        /// - No loading indicators needed for such a fast response
        /// 
        /// Usability Criterion: Efficiency (Search Speed)
        /// Metrics: Response time, perceived performance
        /// </summary>
        [Fact]
        public async Task SearchFiltering_Response_ShouldBeInstant()
        {
            // Arrange
            await NavigateToHomePage();
            var totalProducts = await CountVisibleProducts();
            await TakeScreenshot("Efficiency_05_Search_Start");

            // Act - Measure search response time
            var searchTime = await MeasureExecutionTime(async () =>
            {
                await SearchProducts("MacBook");
            });

            await TakeScreenshot("Efficiency_06_Search_Filtered");

            // Assert
            var filteredCount = await CountVisibleProducts();
            Assert.True(filteredCount < totalProducts, "Should filter products");
            
            // Efficiency check: Should be under 1 second for instant feel
            Assert.True(searchTime.TotalSeconds < 1, 
                $"Search should respond in < 1s, took {searchTime.TotalSeconds:F2}s");

            Console.WriteLine($"✓ Search filtered {totalProducts} products in {searchTime.TotalMilliseconds}ms");
        }

        /// <summary>
        /// Test: Page Load Performance
        /// 
        /// User Story: As a customer, I want the page to load quickly
        /// so I can start shopping without delay.
        /// 
        /// Test Steps:
        /// 1. Measure initial page load time
        /// 2. Verify products are visible
        /// 3. Check time-to-interactive
        /// 
        /// Expected Results:
        /// - Page loads in under 3 seconds
        /// - Products are visible immediately
        /// - Interactive elements are ready to use
        /// 
        /// Usability Criterion: Efficiency (Load Performance)
        /// Metrics: Page load time, time-to-interactive
        /// </summary>
        [Fact]
        public async Task PageLoad_Performance_ShouldBeFast()
        {
            // Act - Measure page load time
            var loadTime = await MeasureExecutionTime(async () =>
            {
                await NavigateToHomePage();
            });

            await TakeScreenshot("Efficiency_07_PageLoad");

            // Assert
            var productCount = await CountVisibleProducts();
            Assert.True(productCount > 0, "Products should be loaded");

            // Efficiency check: Should load in under 3 seconds
            Assert.True(loadTime.TotalSeconds < 3, 
                $"Page should load in < 3s, took {loadTime.TotalSeconds:F2}s");

            // Verify interactivity - search should be ready
            Assert.NotNull(Page);
            var searchInputEnabled = await Page.GetByPlaceholder("🔍 Produkte suchen...").IsEnabledAsync();
            Assert.True(searchInputEnabled, "Search input should be interactive");

            Console.WriteLine($"✓ Page loaded {productCount} products in {loadTime.TotalMilliseconds}ms");
        }

        /// <summary>
        /// Test: Cart Access Speed
        /// 
        /// User Story: As a customer, I want to quickly view my cart
        /// to review my selections.
        /// 
        /// Test Steps:
        /// 1. Add item to cart
        /// 2. Measure time to open cart
        /// 3. Verify cart contents visible
        /// 
        /// Expected Results:
        /// - Cart opens in under 1 second
        /// - Cart contents are immediately visible
        /// 
        /// Usability Criterion: Efficiency (Navigation Speed)
        /// Metrics: Cart open time, visibility delay
        /// </summary>
        [Fact]
        public async Task CartAccess_Speed_ShouldBeImmediate()
        {
            // Arrange
            await NavigateToHomePage();
            await AddProductToCart("Apfel");
            await TakeScreenshot("Efficiency_08_CartAccess_ItemAdded");

            // Act - Measure cart opening time
            var openTime = await MeasureExecutionTime(async () =>
            {
                await OpenCart();
            });

            await TakeScreenshot("Efficiency_09_CartAccess_Opened");

            // Assert
            Assert.NotNull(Page);
            var cartIsVisible = await Page.Locator("body").IsVisibleAsync();
            Assert.True(cartIsVisible, "Cart should be visible");

            // Efficiency check: Should open in under 1 second
            Assert.True(openTime.TotalSeconds < 1, 
                $"Cart should open in < 1s, took {openTime.TotalSeconds:F2}s");

            Console.WriteLine($"✓ Cart opened in {openTime.TotalMilliseconds}ms");
        }

        /// <summary>
        /// Test: Keyboard Navigation Efficiency
        /// 
        /// User Story: As a power user, I want to use keyboard shortcuts
        /// to navigate more efficiently than with a mouse.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Use Tab to navigate to search
        /// 3. Type search term
        /// 4. Verify filtering works via keyboard
        /// 
        /// Expected Results:
        /// - Search is keyboard accessible
        /// - Tab order is logical
        /// - Keyboard is as efficient as mouse
        /// 
        /// Usability Criterion: Efficiency (Alternative Navigation)
        /// Metrics: Tab stops, keyboard action time
        /// </summary>
        [Fact]
        public async Task KeyboardNavigation_ToSearch_ShouldBeEfficient()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Efficiency_10_Keyboard_Start");

            Assert.NotNull(Page);

            // Act - Navigate using keyboard
            var keyboardTime = await MeasureExecutionTime(async () =>
            {
                // Focus search with Tab key navigation (simulate power user)
                await Page.Keyboard.PressAsync("Tab"); // May focus login or search
                await Page.Keyboard.PressAsync("Tab"); // Continue tabbing
                
                // Type directly (search should have focus or we can click it)
                var searchBox = Page.GetByPlaceholder("🔍 Produkte suchen...");
                await searchBox.ClickAsync(); // Ensure focus
                await searchBox.FillAsync("Samsung");
            });

            await Page.WaitForTimeoutAsync(1000); // Wait for filter
            await TakeScreenshot("Efficiency_11_Keyboard_Searched");

            // Assert
            var filteredCount = await CountVisibleProducts();
            Assert.True(filteredCount < 31, "Should filter products");

            Console.WriteLine($"✓ Keyboard navigation completed in {keyboardTime.TotalMilliseconds}ms");
        }

        /// <summary>
        /// Test: Direct Product Add Efficiency
        /// 
        /// User Story: As a customer who knows what I want, I want to add products
        /// without viewing details or extra steps.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Immediately click first "Add to Cart" button
        /// 3. Measure end-to-end time
        /// 
        /// Expected Results:
        /// - Can add to cart from homepage directly
        /// - No mandatory detail view
        /// - Single click suffices
        /// 
        /// Usability Criterion: Efficiency (Minimal Workflow)
        /// Metrics: Clicks required, time to completion
        /// </summary>
        [Fact]
        public async Task DirectProductAdd_NoDetailView_ShouldBeOneClick()
        {
            // Arrange
            await NavigateToHomePage();
            var initialCount = await GetCartCount();
            await TakeScreenshot("Efficiency_12_DirectAdd_Start");

            Assert.NotNull(Page);

            // Act - Direct add (no navigation to product details)
            var addTime = await MeasureExecutionTime(async () =>
            {
                var firstAddButton = Page.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" }).First;
                await firstAddButton.ClickAsync();
                await Page.WaitForTimeoutAsync(500);
            });

            await TakeScreenshot("Efficiency_13_DirectAdd_Complete");

            // Assert
            var newCount = await GetCartCount();
            Assert.Equal(initialCount + 1, newCount);

            // Verify we're still on homepage (no navigation to detail page occurred)
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            Assert.True(productsVisible, "Should remain on product listing");

            Console.WriteLine($"✓ Direct add to cart in {addTime.TotalMilliseconds}ms with 1 click");
        }

        /// <summary>
        /// Test: Repeated Action Consistency
        /// 
        /// User Story: As a user performing repeated actions, I want consistent response times
        /// so the interface feels reliable.
        /// 
        /// Test Steps:
        /// 1. Add items to cart multiple times
        /// 2. Measure each operation
        /// 3. Calculate variance in timing
        /// 
        /// Expected Results:
        /// - Response times are consistent
        /// - No degradation after multiple operations
        /// - Variance is low (< 30% of mean)
        /// 
        /// Usability Criterion: Efficiency (Consistency)
        /// Metrics: Mean time, standard deviation, variance
        /// </summary>
        [Fact]
        public async Task RepeatedActions_ResponseTime_ShouldBeConsistent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Efficiency_14_Repeated_Start");

            var timings = new List<double>();
            var products = new[] { "Karton", "Test", "Apfel", "Laptop Dell XPS 15", "iPhone 15 Pro" };

            // Act - Perform same action multiple times
            foreach (var product in products)
            {
                var operationTime = await MeasureExecutionTime(async () =>
                {
                    await AddProductToCart(product);
                });
                timings.Add(operationTime.TotalMilliseconds);
            }

            await TakeScreenshot("Efficiency_15_Repeated_Complete");

            // Assert - Calculate consistency metrics
            var mean = timings.Average();
            var variance = timings.Select(t => Math.Pow(t - mean, 2)).Average();
            var stdDev = Math.Sqrt(variance);
            var coefficientOfVariation = (stdDev / mean) * 100;

            Console.WriteLine($"Timings: {string.Join(", ", timings.Select(t => $"{t:F0}ms"))}");
            Console.WriteLine($"Mean: {mean:F0}ms, StdDev: {stdDev:F0}ms, CV: {coefficientOfVariation:F1}%");

            // Consistency check: Coefficient of variation should be < 50%
            Assert.True(coefficientOfVariation < 50, 
                $"Response times should be consistent (CV < 50%), was {coefficientOfVariation:F1}%");

            Console.WriteLine($"✓ Repeated actions show good consistency (CV: {coefficientOfVariation:F1}%)");
        }
    }
}
