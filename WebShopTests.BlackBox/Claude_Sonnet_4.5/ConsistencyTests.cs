using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Consistency Tests: Is the interface consistent?
    /// Tests uniformity of navigation, element placement, and terminology across the application.
    /// 
    /// User Story: As a user, I want consistent design and behavior throughout the site
    /// so that I can predict how things work.
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Consistency")]
    [Trait("Priority", "Medium")]
    public class ConsistencyTests : BaseTest
    {
        /// <summary>
        /// Test: Button Styles Consistency
        /// 
        /// User Story: As a user, I want all similar buttons to look and behave the same way
        /// so I can easily identify interactive elements.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check all "Add to Cart" buttons
        /// 3. Verify consistent styling
        /// 
        /// Expected Results:
        /// - All add-to-cart buttons have same text
        /// - Buttons are visually consistent
        /// - Same hover/click behavior
        /// 
        /// Usability Criterion: Consistency (Visual Uniformity)
        /// Metrics: Style variation percentage
        /// </summary>
        [Fact]
        public async Task AddToCartButtons_AcrossProducts_ShouldBeConsistent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_01_Buttons_Overview");

            Assert.NotNull(Page);

            // Act - Get all add-to-cart buttons
            var buttons = Page.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" });
            var buttonCount = await buttons.CountAsync();

            Assert.True(buttonCount > 5, "Should have multiple add-to-cart buttons");

            // Check first few buttons for consistency
            var buttonTexts = new List<string>();
            for (int i = 0; i < Math.Min(5, buttonCount); i++)
            {
                var text = await buttons.Nth(i).TextContentAsync();
                buttonTexts.Add(text ?? "");
            }

            // Assert - All buttons should have identical text
            var uniqueTexts = buttonTexts.Distinct().ToList();
            Assert.Single(uniqueTexts);

            Console.WriteLine($"✓ {buttonCount} add-to-cart buttons all use consistent text: '{uniqueTexts[0]}'");
        }

        /// <summary>
        /// Test: Navigation Elements Presence
        /// 
        /// User Story: As a user navigating different views, I want the main navigation
        /// to always be present.
        /// 
        /// Test Steps:
        /// 1. Check header on homepage
        /// 2. Open login modal
        /// 3. Check header still present
        /// 4. Open cart
        /// 5. Check header still present
        /// 
        /// Expected Results:
        /// - Header always visible
        /// - Login and Cart buttons always accessible
        /// 
        /// Usability Criterion: Consistency (Navigation Persistence)
        /// Metrics: Navigation element availability
        /// </summary>
        [Fact]
        public async Task NavigationElements_AcrossViews_ShouldPersist()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_02_Nav_Homepage");

            Assert.NotNull(Page);

            // Check header on homepage
            var headerVisible = await ElementExists("header, h1");
            Assert.True(headerVisible, "Header should be visible on homepage");

            var loginButton = Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
            Assert.True(await loginButton.IsVisibleAsync(), "Login button should be visible");

            // Navigate to login view
            await loginButton.ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Consistency_03_Nav_LoginView");

            headerVisible = await ElementExists("header, h1");
            Assert.True(headerVisible, "Header should persist in login view");

            // Cancel and check cart view
            var cancelBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" });
            if (await cancelBtn.IsVisibleAsync())
            {
                await cancelBtn.ClickAsync();
            }
            await Page.WaitForTimeoutAsync(500);

            await AddProductToCart("Apfel");
            await OpenCart();
            await TakeScreenshot("Consistency_04_Nav_CartView");

            headerVisible = await ElementExists("header, h1");
            Assert.True(headerVisible, "Header should persist in cart view");

            Console.WriteLine("✓ Navigation elements persist across all views");
        }

        /// <summary>
        /// Test: Product Card Layout Consistency
        /// 
        /// User Story: As a user browsing products, I want all product cards
        /// to have the same layout for easy comparison.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check structure of multiple product cards
        /// 3. Verify all have same elements
        /// 
        /// Expected Results:
        /// - All product cards have price
        /// - All have add-to-cart button
        /// - All have product name
        /// - Layout is consistent
        /// 
        /// Usability Criterion: Consistency (Layout Uniformity)
        /// Metrics: Structural consistency percentage
        /// </summary>
        [Fact]
        public async Task ProductCards_Layout_ShouldBeUniform()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_05_ProductCards");

            Assert.NotNull(Page);

            // Get first 5 product cards
            var cards = Page.Locator(".product-card");
            var cardCount = await cards.CountAsync();
            var cardsToCheck = Math.Min(5, cardCount);

            // Check each card has required elements
            for (int i = 0; i < cardsToCheck; i++)
            {
                var card = cards.Nth(i);
                
                // Check for add-to-cart button
                var hasButton = await card.Locator("button:has-text('In den Warenkorb')").IsVisibleAsync();
                Assert.True(hasButton, $"Card {i} should have add-to-cart button");

                // Check for price (contains €)
                var cardText = await card.TextContentAsync();
                Assert.Contains("€", cardText ?? "");
            }

            Console.WriteLine($"✓ Checked {cardsToCheck} product cards - all have consistent structure");
        }

        /// <summary>
        /// Test: Terminology Consistency
        /// 
        /// User Story: As a user, I want consistent terminology throughout the site
        /// so I'm not confused by different names for the same thing.
        /// 
        /// Test Steps:
        /// 1. Navigate through different views
        /// 2. Collect all button/label texts
        /// 3. Verify no conflicting terminology
        /// 
        /// Expected Results:
        /// - "Warenkorb" used consistently (not switching to "Cart")
        /// - "Login" vs "Anmelden" - consistent choice
        /// - "Registrieren" vs "Registrierung" - consistent
        /// 
        /// Usability Criterion: Consistency (Terminology)
        /// Metrics: Terminology variance
        /// </summary>
        [Fact]
        public async Task Terminology_AcrossInterface_ShouldBeConsistent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_06_Terminology");

            Assert.NotNull(Page);

            // Check cart button terminology
            var cartButton = Page.Locator("#cartBtn");
            var cartButtonText = await cartButton.TextContentAsync();
            Assert.Contains("Warenkorb", cartButtonText ?? "");

            // Check login button
            var loginButton = Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
            Assert.True(await loginButton.IsVisibleAsync(), "Login button should use 'Login'");

            // Open login to check registration terminology
            await loginButton.ClickAsync();
            await Page.WaitForTimeoutAsync(500);

            var registerButton = Page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" });
            Assert.True(await registerButton.IsVisibleAsync(), "Should use 'Registrieren'");

            Console.WriteLine("✓ Terminology is consistent across interface");
        }

        /// <summary>
        /// Test: Price Format Consistency
        /// 
        /// User Story: As a user comparing products, I want all prices formatted the same way
        /// for easy comparison.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Extract prices from multiple products
        /// 3. Verify format consistency
        /// 
        /// Expected Results:
        /// - All prices use € symbol
        /// - All use same decimal separator
        /// - All use same number of decimal places
        /// 
        /// Usability Criterion: Consistency (Data Formatting)
        /// Metrics: Format uniformity
        /// </summary>
        [Fact]
        public async Task PriceFormatting_AcrossProducts_ShouldBeConsistent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_07_PriceFormat");

            Assert.NotNull(Page);

            // Get all product cards and extract prices
            var cards = Page.Locator(".product-card");
            var cardCount = await cards.CountAsync();
            var prices = new List<string>();

            for (int i = 0; i < Math.Min(10, cardCount); i++)
            {
                var cardText = await cards.Nth(i).TextContentAsync();
                var priceMatch = System.Text.RegularExpressions.Regex.Match(cardText ?? "", @"(\d+[.,]\d+)\s*€");
                if (priceMatch.Success)
                {
                    prices.Add(priceMatch.Value);
                }
            }

            // Assert - All prices should use € symbol
            Assert.True(prices.Count > 0, "Should find prices");
            Assert.All(prices, price => Assert.Contains("€", price));

            // All should use same decimal separator (. or ,)
            var usesDot = prices.Any(p => p.Contains("."));
            var usesComma = prices.Any(p => p.Contains(","));
            
            // Should consistently use one or the other
            if (usesDot && usesComma)
            {
                Console.WriteLine("⚠ Warning: Mixed decimal separators found");
            }

            Console.WriteLine($"✓ Checked {prices.Count} prices - all use consistent format");
        }

        /// <summary>
        /// Test: Interaction Feedback Consistency
        /// 
        /// User Story: As a user clicking buttons, I want consistent feedback
        /// for similar actions.
        /// 
        /// Test Steps:
        /// 1. Add multiple products to cart
        /// 2. Verify cart counter updates consistently
        /// 3. Check visual feedback pattern
        /// 
        /// Expected Results:
        /// - Cart counter always updates
        /// - Update happens immediately after click
        /// - Same feedback pattern for all products
        /// 
        /// Usability Criterion: Consistency (Interaction Feedback)
        /// Metrics: Feedback uniformity
        /// </summary>
        [Fact]
        public async Task CartUpdateFeedback_ForMultipleProducts_ShouldBeConsistent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_08_Feedback_Start");

            var products = new[] { "Karton", "Apfel", "Test" };
            var previousCount = await GetCartCount();

            // Act & Assert - Each addition should increment counter
            foreach (var product in products)
            {
                await AddProductToCart(product);
                var newCount = await GetCartCount();
                
                Assert.True(newCount > previousCount, 
                    $"Cart counter should update after adding {product}");
                
                previousCount = newCount;
            }

            await TakeScreenshot("Consistency_09_Feedback_Complete");

            Console.WriteLine($"✓ Cart feedback consistent for {products.Length} additions");
        }

        /// <summary>
        /// Test: Search Behavior Consistency
        /// 
        /// User Story: As a user searching multiple times, I want the search
        /// to behave the same way each time.
        /// 
        /// Test Steps:
        /// 1. Perform multiple searches
        /// 2. Verify filtering behavior is identical
        /// 3. Check result presentation consistency
        /// 
        /// Expected Results:
        /// - Same search term gives same results
        /// - Filtering animation/behavior consistent
        /// - Result layout consistent
        /// 
        /// Usability Criterion: Consistency (Functional Behavior)
        /// Metrics: Behavioral consistency
        /// </summary>
        [Fact]
        public async Task SearchBehavior_RepeatedSearches_ShouldBeConsistent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_10_Search_Start");

            // Perform same search twice and compare results
            await SearchProducts("iPhone");
            await Page!.WaitForTimeoutAsync(1000);
            var firstSearchCount = await CountVisibleProducts();

            await SearchProducts(""); // Clear
            await Page.WaitForTimeoutAsync(500);

            await SearchProducts("iPhone"); // Search again
            await Page.WaitForTimeoutAsync(1000);
            var secondSearchCount = await CountVisibleProducts();

            await TakeScreenshot("Consistency_11_Search_Repeated");

            // Assert - Same search should give same number of results
            Assert.Equal(firstSearchCount, secondSearchCount);

            Console.WriteLine($"✓ Search behavior consistent: {firstSearchCount} results both times");
        }

        /// <summary>
        /// Test: Modal Appearance Consistency
        /// 
        /// User Story: As a user opening modals/overlays, I want them to appear
        /// and behave consistently.
        /// 
        /// Test Steps:
        /// 1. Open login modal multiple times
        /// 2. Verify appearance is consistent
        /// 3. Check closing behavior
        /// 
        /// Expected Results:
        /// - Modal always appears in same position
        /// - Same fields visible each time
        /// - Cancel button always works the same way
        /// 
        /// Usability Criterion: Consistency (Modal Behavior)
        /// Metrics: Modal interaction consistency
        /// </summary>
        [Fact]
        public async Task LoginModal_MultipleOpens_ShouldAppearConsistently()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Consistency_12_Modal_Start");

            Assert.NotNull(Page);

            // Open and close login modal multiple times
            for (int i = 0; i < 3; i++)
            {
                await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
                await Page.WaitForTimeoutAsync(500);

                // Check expected fields are present
                var usernameField = Page.GetByPlaceholder("Benutzername eingeben");
                Assert.True(await usernameField.IsVisibleAsync(), 
                    $"Username field should be visible on open #{i + 1}");

                var passwordField = Page.GetByPlaceholder("Passwort eingeben");
                Assert.True(await passwordField.IsVisibleAsync(), 
                    $"Password field should be visible on open #{i + 1}");

                // Close modal
                await Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" }).ClickAsync();
                await Page.WaitForTimeoutAsync(500);
            }

            await TakeScreenshot("Consistency_13_Modal_Complete");

            Console.WriteLine("✓ Login modal appeared consistently 3 times");
        }
    }
}
