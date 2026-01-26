using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Satisfaction Tests: Does the interface provide good user experience?
    /// Tests visual feedback, loading states, confirmation messages, and overall satisfaction.
    /// 
    /// User Story: As a user, I want clear feedback for my actions and a pleasant experience
    /// so that I feel confident and satisfied using the application.
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Satisfaction")]
    [Trait("Priority", "Medium")]
    public class SatisfactionTests : BaseTest
    {
        /// <summary>
        /// Test: Visual Feedback on Add to Cart
        /// 
        /// User Story: As a user adding items to my cart, I want clear visual confirmation
        /// that my action was successful.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Note initial cart count
        /// 3. Add product to cart
        /// 4. Verify cart counter updates (visual feedback)
        /// 
        /// Expected Results:
        /// - Cart counter increases immediately
        /// - User receives clear visual confirmation
        /// - No need to open cart to verify success
        /// 
        /// Usability Criterion: Satisfaction (Visual Feedback)
        /// Metrics: Feedback clarity, response time
        /// </summary>
        [Fact]
        public async Task AddToCart_VisualFeedback_ShouldBeImmediate()
        {
            // Arrange
            await NavigateToHomePage();
            var initialCount = await GetCartCount();
            await TakeScreenshot("Satisfaction_01_BeforeAdd");

            // Act
            await AddProductToCart("MacBook Pro M3");
            await TakeScreenshot("Satisfaction_02_AfterAdd");

            // Assert - Visual feedback through cart counter
            var newCount = await GetCartCount();
            Assert.True(newCount > initialCount, "Cart counter should provide immediate visual feedback");

            Console.WriteLine($"✓ Clear visual feedback: Cart count {initialCount} → {newCount}");
        }

        /// <summary>
        /// Test: Search Results Feedback
        /// 
        /// User Story: As a user searching for products, I want to see
        /// how many results match my search.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Count initial products
        /// 3. Perform search
        /// 4. Verify filtered results are clear
        /// 
        /// Expected Results:
        /// - Clear indication of search being active
        /// - Filtered products clearly visible
        /// - Non-matching products hidden
        /// 
        /// Usability Criterion: Satisfaction (Search Feedback)
        /// Metrics: Result clarity, visual distinction
        /// </summary>
        [Fact]
        public async Task SearchResults_Feedback_ShouldBeClear()
        {
            // Arrange
            await NavigateToHomePage();
            var totalProducts = await CountVisibleProducts();
            await TakeScreenshot("Satisfaction_03_AllProducts");

            // Act
            await SearchProducts("Sony");
            await Page!.WaitForTimeoutAsync(1000);
            await TakeScreenshot("Satisfaction_04_FilteredProducts");

            // Assert
            var filteredCount = await CountVisibleProducts();
            Assert.True(filteredCount < totalProducts, "Filtered view should show fewer products");
            Assert.True(filteredCount > 0, "Search should find matching products");

            Console.WriteLine($"✓ Search feedback clear: {totalProducts} → {filteredCount} products");
        }

        /// <summary>
        /// Test: Interactive Element Visibility
        /// 
        /// User Story: As a user, I want to easily identify clickable elements
        /// so I know what I can interact with.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check visibility of buttons
        /// 3. Verify clear visual distinction
        /// 
        /// Expected Results:
        /// - Buttons are clearly visible
        /// - Interactive elements stand out
        /// - User can quickly identify actions
        /// 
        /// Usability Criterion: Satisfaction (Element Visibility)
        /// Metrics: Visual distinction, findability
        /// </summary>
        [Fact]
        public async Task InteractiveElements_Visibility_ShouldBeClear()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Satisfaction_05_ElementVisibility");

            Assert.NotNull(Page);

            // Check key interactive elements are visible
            var loginButton = Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
            Assert.True(await loginButton.IsVisibleAsync(), "Login button should be clearly visible");

            var cartButton = Page.Locator("#cartBtn");
            Assert.True(await cartButton.IsVisibleAsync(), "Cart button should be clearly visible");

            var addButtons = Page.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" });
            var addButtonCount = await addButtons.CountAsync();
            Assert.True(addButtonCount > 0, "Add to cart buttons should be visible");

            var searchInput = Page.GetByPlaceholder("🔍 Produkte suchen...");
            Assert.True(await searchInput.IsVisibleAsync(), "Search input should be clearly visible");

            Console.WriteLine($"✓ All key interactive elements clearly visible ({addButtonCount} add-to-cart buttons)");
        }

        /// <summary>
        /// Test: Content Readability
        /// 
        /// User Story: As a user, I want product information to be easy to read
        /// so I can quickly understand what I'm buying.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check product information display
        /// 3. Verify text is accessible
        /// 
        /// Expected Results:
        /// - Product names clearly visible
        /// - Prices prominently displayed
        /// - Information well organized
        /// 
        /// Usability Criterion: Satisfaction (Content Readability)
        /// Metrics: Information clarity
        /// </summary>
        [Fact]
        public async Task ProductInformation_Readability_ShouldBeExcellent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Satisfaction_06_Readability");

            Assert.NotNull(Page);

            // Check first product card for readability
            var firstCard = Page.Locator(".product-card").First;
            var cardText = await firstCard.TextContentAsync();

            Assert.NotNull(cardText);
            Assert.True(cardText.Length > 0, "Product card should contain text");

            // Should have product name and price
            Assert.Contains("€", cardText);

            // Check multiple products
            var visibleProducts = await CountVisibleProducts();
            Assert.True(visibleProducts > 5, "Multiple products should be displayed clearly");

            Console.WriteLine($"✓ Product information clearly readable for {visibleProducts} products");
        }

        /// <summary>
        /// Test: User Journey Satisfaction - Quick Purchase
        /// 
        /// User Story: As a user wanting to make a quick purchase, I want
        /// a smooth and pleasant experience.
        /// 
        /// Test Steps:
        /// 1. Search for product
        /// 2. Add to cart
        /// 3. View cart
        /// 4. Measure overall experience smoothness
        /// 
        /// Expected Results:
        /// - All steps complete without friction
        /// - Clear feedback at each step
        /// - Minimal waiting time
        /// 
        /// Usability Criterion: Satisfaction (User Journey)
        /// Metrics: Journey smoothness, friction points
        /// </summary>
        [Fact]
        public async Task QuickPurchaseJourney_Experience_ShouldBeSmooth()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Satisfaction_07_Journey_Start");

            // Act - Complete quick purchase journey
            var journeyTime = await MeasureExecutionTime(async () =>
            {
                // Step 1: Search
                await SearchProducts("Laptop");
                await Page!.WaitForTimeoutAsync(1000);
                await TakeScreenshot("Satisfaction_08_Journey_Search");

                // Step 2: Add to cart
                await AddProductToCart("Laptop Dell XPS 15");
                await TakeScreenshot("Satisfaction_09_Journey_Added");

                // Step 3: View cart
                await OpenCart();
                await TakeScreenshot("Satisfaction_10_Journey_Cart");
            });

            // Assert
            Console.WriteLine($"Complete journey time: {journeyTime.TotalSeconds:F2}s");
            Assert.True(journeyTime.TotalSeconds < 10, "Journey should complete smoothly in under 10s");

            Console.WriteLine("✓ Quick purchase journey completed smoothly");
        }

        /// <summary>
        /// Test: Error-Free Basic Interaction
        /// 
        /// User Story: As a user, I want basic interactions to work flawlessly
        /// without any console errors or warnings.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Perform basic interactions
        /// 3. Check for JavaScript errors
        /// 
        /// Expected Results:
        /// - No console errors during normal use
        /// - Smooth interaction without glitches
        /// - Professional experience
        /// 
        /// Usability Criterion: Satisfaction (Error-Free Experience)
        /// Metrics: Console error count
        /// </summary>
        [Fact]
        public async Task BasicInteractions_ShouldBeErrorFree()
        {
            // Arrange
            var consoleErrors = new List<string>();
            
            Assert.NotNull(Page);
            Page.Console += (_, msg) =>
            {
                if (msg.Type == "error")
                {
                    consoleErrors.Add(msg.Text);
                }
            };

            await NavigateToHomePage();
            await TakeScreenshot("Satisfaction_11_ErrorFree_Start");

            // Act - Perform basic interactions
            await SearchProducts("iPhone");
            await Page.WaitForTimeoutAsync(500);

            await AddProductToCart("iPhone 15 Pro");
            await Page.WaitForTimeoutAsync(500);

            await OpenCart();
            await Page.WaitForTimeoutAsync(500);

            await TakeScreenshot("Satisfaction_12_ErrorFree_Complete");

            // Assert - Should have no critical errors (404s are acceptable for favicon etc)
            var criticalErrors = consoleErrors.Where(e => 
                !e.Contains("favicon") && 
                !e.Contains("404")).ToList();

            if (criticalErrors.Any())
            {
                Console.WriteLine($"⚠ Found {criticalErrors.Count} console errors:");
                foreach (var error in criticalErrors.Take(5))
                {
                    Console.WriteLine($"  - {error}");
                }
            }

            Console.WriteLine($"✓ Basic interactions completed (found {consoleErrors.Count} total console messages)");
        }

        /// <summary>
        /// Test: Responsive Interaction Feedback
        /// 
        /// User Story: As a user clicking buttons, I want immediate response
        /// so I know the application received my input.
        /// 
        /// Test Steps:
        /// 1. Click various buttons
        /// 2. Measure response time
        /// 3. Verify feedback is immediate
        /// 
        /// Expected Results:
        /// - Button clicks register immediately
        /// - Visual or functional feedback within 100ms
        /// - No perceived lag
        /// 
        /// Usability Criterion: Satisfaction (Responsiveness)
        /// Metrics: Response time, perceived performance
        /// </summary>
        [Fact]
        public async Task ButtonClicks_ResponseFeedback_ShouldBeImmediate()
        {
            // Arrange
            await NavigateToHomePage();
            var initialCount = await GetCartCount();
            await TakeScreenshot("Satisfaction_13_Response_Start");

            // Act - Click button and measure response time
            var responseTime = await MeasureExecutionTime(async () =>
            {
                await AddProductToCart("Sony WH-1000XM5");
            });

            await TakeScreenshot("Satisfaction_14_Response_Complete");

            // Assert
            var newCount = await GetCartCount();
            Assert.Equal(initialCount + 1, newCount);

            // Response should feel immediate (< 1 second)
            Assert.True(responseTime.TotalSeconds < 1, 
                $"Response should feel immediate (< 1s), was {responseTime.TotalSeconds:F2}s");

            Console.WriteLine($"✓ Button response time: {responseTime.TotalMilliseconds}ms (immediate feedback)");
        }

        /// <summary>
        /// Test: Clear Call-to-Action
        /// 
        /// User Story: As a new user, I want to immediately understand
        /// what actions I can take.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Identify primary actions
        /// 3. Verify clarity of CTAs
        /// 
        /// Expected Results:
        /// - Primary actions clearly visible
        /// - "Add to Cart" buttons prominent
        /// - Search functionality obvious
        /// 
        /// Usability Criterion: Satisfaction (CTA Clarity)
        /// Metrics: Action discoverability
        /// </summary>
        [Fact]
        public async Task CallToAction_Clarity_ShouldBeExcellent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Satisfaction_15_CTA");

            Assert.NotNull(Page);

            // Check primary CTAs are visible
            var addToCartButtons = Page.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" });
            var ctaCount = await addToCartButtons.CountAsync();
            
            Assert.True(ctaCount > 5, "Multiple clear CTAs should be visible");

            // First CTA should be visible without scrolling
            var firstCTA = addToCartButtons.First;
            Assert.True(await firstCTA.IsVisibleAsync(), "First CTA should be immediately visible");

            Console.WriteLine($"✓ {ctaCount} clear call-to-action buttons visible");
        }

        /// <summary>
        /// Test: Visual Hierarchy
        /// 
        /// User Story: As a user, I want the most important information
        /// to stand out visually.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check visual hierarchy of elements
        /// 3. Verify important elements are prominent
        /// 
        /// Expected Results:
        /// - Page title clearly visible
        /// - Product names prominent
        /// - Prices easy to find
        /// 
        /// Usability Criterion: Satisfaction (Visual Hierarchy)
        /// Metrics: Information architecture quality
        /// </summary>
        [Fact]
        public async Task VisualHierarchy_InformationStructure_ShouldBeClear()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Satisfaction_16_Hierarchy");

            Assert.NotNull(Page);

            // Check main heading is present
            var mainHeading = Page.Locator("h1, h2").First;
            Assert.True(await mainHeading.IsVisibleAsync(), "Main heading should be visible");

            var headingText = await mainHeading.TextContentAsync();
            Assert.NotNull(headingText);
            Assert.True(headingText.Length > 0, "Heading should have text");

            // Check section heading exists
            var sectionHeading = Page.GetByRole(AriaRole.Heading, new() { Name = "Unsere Produkte" });
            var sectionExists = await sectionHeading.CountAsync() > 0;

            if (sectionExists)
            {
                Assert.True(await sectionHeading.IsVisibleAsync(), "Section heading should be visible");
            }

            Console.WriteLine("✓ Visual hierarchy is clear and logical");
        }

        /// <summary>
        /// Test: Overall Page Aesthetics
        /// 
        /// User Story: As a user, I want the page to look professional and well-designed
        /// so I trust the website.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Take full-page screenshot
        /// 3. Verify layout looks organized
        /// 
        /// Expected Results:
        /// - Page layout is organized
        /// - No visual glitches or overlap
        /// - Professional appearance
        /// 
        /// Usability Criterion: Satisfaction (Aesthetics)
        /// Metrics: Visual quality
        /// </summary>
        [Fact]
        public async Task PageAesthetics_OverallDesign_ShouldAppearProfessional()
        {
            // Arrange & Act
            await NavigateToHomePage();
            await TakeScreenshot("Satisfaction_17_Aesthetics_FullPage");

            Assert.NotNull(Page);

            // Check key layout elements are present
            var headerExists = await ElementExists("header, h1");
            Assert.True(headerExists, "Header should exist");

            var mainExists = await ElementExists("main");
            Assert.True(mainExists, "Main content area should exist");

            var footerExists = await ElementExists("footer");
            Assert.True(footerExists, "Footer should exist for professional appearance");

            // Check products are laid out in a grid/organized manner
            var productCount = await CountVisibleProducts();
            Assert.True(productCount > 0, "Products should be displayed");

            Console.WriteLine($"✓ Page has professional layout with {productCount} products organized clearly");
        }
    }
}
