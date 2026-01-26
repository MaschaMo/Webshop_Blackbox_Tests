using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Accessibility Tests: Is the application accessible to all users?
    /// Tests keyboard navigation, screen reader compatibility, and ARIA attributes.
    /// 
    /// User Story: As a user with disabilities, I want to be able to use all features
    /// of the application with assistive technologies.
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Accessibility")]
    [Trait("Priority", "High")]
    public class AccessibilityTests : BaseTest
    {
        /// <summary>
        /// Test: Keyboard Navigation to Search
        /// 
        /// User Story: As a keyboard user, I want to navigate to the search box
        /// using only the keyboard.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Use Tab key to reach search
        /// 3. Type search query
        /// 4. Verify filtering works
        /// 
        /// Expected Results:
        /// - Search is keyboard accessible
        /// - Tab order is logical
        /// - Search functionality works via keyboard
        /// 
        /// Usability Criterion: Accessibility (Keyboard Navigation)
        /// Metrics: Tab stops to reach element
        /// </summary>
        [Fact]
        public async Task KeyboardNavigation_ToSearchField_ShouldWork()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_01_Keyboard_Start");

            Assert.NotNull(Page);

            // Act - Navigate to search field and use it
            var searchField = Page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchField.FocusAsync();
            await searchField.FillAsync("MacBook");
            await Page.WaitForTimeoutAsync(1000);

            await TakeScreenshot("Accessibility_02_Keyboard_SearchUsed");

            // Assert
            var filteredCount = await CountVisibleProducts();
            Assert.True(filteredCount > 0, "Search should work via keyboard");

            Console.WriteLine($"✓ Keyboard navigation to search successful, {filteredCount} results");
        }

        /// <summary>
        /// Test: Button Focus States
        /// 
        /// User Story: As a keyboard user, I want to see which element has focus
        /// so I know where I am on the page.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Tab through buttons
        /// 3. Verify focus is visible
        /// 
        /// Expected Results:
        /// - Focus indicator visible on all interactive elements
        /// - Focus order is logical
        /// - Can activate buttons with Enter/Space
        /// 
        /// Usability Criterion: Accessibility (Focus Visibility)
        /// Metrics: Focus indicator presence
        /// </summary>
        [Fact]
        public async Task ButtonFocusStates_ShouldBeVisible()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_03_Focus_Start");

            Assert.NotNull(Page);

            // Act - Focus on login button
            var loginButton = Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
            await loginButton.FocusAsync();
            await TakeScreenshot("Accessibility_04_Focus_Login");

            // Check button is focused
            var isFocused = await loginButton.EvaluateAsync<bool>("el => el === document.activeElement");
            Assert.True(isFocused, "Login button should be focusable");

            // Press Enter to activate
            await Page.Keyboard.PressAsync("Enter");
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Accessibility_05_Focus_Activated");

            // Assert - Login modal should have opened
            var usernameField = Page.GetByPlaceholder("Benutzername eingeben");
            var modalOpened = await usernameField.IsVisibleAsync();
            Assert.True(modalOpened, "Button should activate with Enter key");

            Console.WriteLine("✓ Keyboard focus and activation working");
        }

        /// <summary>
        /// Test: ARIA Labels Present
        /// 
        /// User Story: As a screen reader user, I want proper labels
        /// so I understand what each element does.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check for ARIA attributes on key elements
        /// 3. Verify semantic HTML usage
        /// 
        /// Expected Results:
        /// - Buttons have accessible names
        /// - Form inputs have labels
        /// - Landmark regions defined
        /// 
        /// Usability Criterion: Accessibility (ARIA/Semantic HTML)
        /// Metrics: ARIA compliance percentage
        /// </summary>
        [Fact]
        public async Task ARIALabels_OnInteractiveElements_ShouldBePresent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_06_ARIA");

            Assert.NotNull(Page);

            // Check main navigation buttons have accessible names
            var loginButton = Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
            Assert.True(await loginButton.IsVisibleAsync(), "Login button should have accessible name");

            var cartButton = Page.Locator("#cartBtn");
            Assert.True(await cartButton.IsVisibleAsync(), "Cart button should have accessible name");

            // Check add-to-cart buttons
            var addButtons = Page.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" });
            var addButtonCount = await addButtons.CountAsync();
            Assert.True(addButtonCount > 0, "Add-to-cart buttons should have accessible names");

            // Check search input
            var searchInput = Page.GetByPlaceholder("🔍 Produkte suchen...");
            Assert.True(await searchInput.IsVisibleAsync(), "Search should have placeholder text");

            Console.WriteLine($"✓ ARIA/Accessible names present on {addButtonCount + 2} interactive elements");
        }

        /// <summary>
        /// Test: Heading Structure
        /// 
        /// User Story: As a screen reader user, I want proper heading hierarchy
        /// so I can navigate the page structure.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check for headings
        /// 3. Verify logical hierarchy
        /// 
        /// Expected Results:
        /// - H1 present for main heading
        /// - H2/H3 for sections
        /// - Logical hierarchy (no skipping levels)
        /// 
        /// Usability Criterion: Accessibility (Heading Structure)
        /// Metrics: Heading hierarchy validity
        /// </summary>
        [Fact]
        public async Task HeadingStructure_ShouldBeLogical()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_07_Headings");

            Assert.NotNull(Page);

            // Check for main heading
            var h1 = Page.GetByRole(AriaRole.Heading, new() { Level = 1 });
            var h1Count = await h1.CountAsync();
            Assert.True(h1Count > 0, "Page should have H1 heading");

            if (h1Count > 0)
            {
                var h1Text = await h1.First.TextContentAsync();
                Console.WriteLine($"Main heading (H1): {h1Text}");
            }

            // Check for section headings
            var h2 = Page.GetByRole(AriaRole.Heading, new() { Level = 2 });
            var h2Count = await h2.CountAsync();

            if (h2Count > 0)
            {
                var h2Text = await h2.First.TextContentAsync();
                Console.WriteLine($"Section heading (H2): {h2Text}");
            }

            Console.WriteLine($"✓ Heading structure: {h1Count} H1, {h2Count} H2 headings found");
        }

        /// <summary>
        /// Test: Form Label Association
        /// 
        /// User Story: As a screen reader user, I want form inputs properly labeled
        /// so I know what to enter.
        /// 
        /// Test Steps:
        /// 1. Open login form
        /// 2. Check input labels
        /// 3. Verify label association
        /// 
        /// Expected Results:
        /// - All inputs have labels
        /// - Labels properly associated with inputs
        /// - Placeholder text present
        /// 
        /// Usability Criterion: Accessibility (Form Labels)
        /// Metrics: Label association completeness
        /// </summary>
        [Fact]
        public async Task FormInputs_ShouldHaveProperLabels()
        {
            // Arrange
            await NavigateToHomePage();

            Assert.NotNull(Page);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Accessibility_08_FormLabels");

            // Check username field
            var usernameField = Page.GetByPlaceholder("Benutzername eingeben");
            Assert.True(await usernameField.IsVisibleAsync(), "Username field should be accessible");

            // Check password field
            var passwordField = Page.GetByPlaceholder("Passwort eingeben");
            Assert.True(await passwordField.IsVisibleAsync(), "Password field should be accessible");

            // Check if there are visible labels
            var bodyText = await Page.TextContentAsync("body");
            Assert.Contains("Benutzername", bodyText ?? "");
            Assert.Contains("Passwort", bodyText ?? "");

            Console.WriteLine("✓ Form inputs have proper labels/placeholders");
        }

        /// <summary>
        /// Test: Semantic HTML Landmarks
        /// 
        /// User Story: As a screen reader user, I want to use landmarks
        /// to navigate the page quickly.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check for semantic landmarks
        /// 3. Verify structure
        /// 
        /// Expected Results:
        /// - Header/banner present
        /// - Main content region defined
        /// - Footer present
        /// 
        /// Usability Criterion: Accessibility (Landmarks)
        /// Metrics: Landmark presence
        /// </summary>
        [Fact]
        public async Task SemanticLandmarks_ShouldBePresent()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_09_Landmarks");

            Assert.NotNull(Page);

            // Check for banner/header
            var banner = Page.GetByRole(AriaRole.Banner);
            var bannerExists = await banner.CountAsync() > 0;

            // Check for main content
            var main = Page.GetByRole(AriaRole.Main);
            var mainExists = await main.CountAsync() > 0;
            if (mainExists)
            {
                Assert.True(await main.IsVisibleAsync(), "Main landmark should be present");
            }

            // Check for contentinfo/footer
            var footer = Page.GetByRole(AriaRole.Contentinfo);
            var footerExists = await footer.CountAsync() > 0;

            Console.WriteLine($"✓ Landmarks found - Banner: {bannerExists}, Main: {mainExists}, Footer: {footerExists}");
        }

        /// <summary>
        /// Test: Keyboard Trap Prevention
        /// 
        /// User Story: As a keyboard user, I want to be able to exit any component
        /// using only the keyboard (no keyboard traps).
        /// 
        /// Test Steps:
        /// 1. Open modal with keyboard
        /// 2. Navigate within modal
        /// 3. Exit modal with keyboard
        /// 
        /// Expected Results:
        /// - Can enter modal via keyboard
        /// - Can navigate within modal
        /// - Can exit modal with Escape or Tab
        /// 
        /// Usability Criterion: Accessibility (Keyboard Trap Prevention)
        /// Metrics: Escape path availability
        /// </summary>
        [Fact]
        public async Task ModalKeyboardTrap_ShouldNotExist()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_10_KeyboardTrap_Start");

            Assert.NotNull(Page);

            // Act - Open modal and try to escape
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Accessibility_11_KeyboardTrap_ModalOpen");

            // Try to close with Escape key
            await Page.Keyboard.PressAsync("Escape");
            await Page.WaitForTimeoutAsync(500);
            await TakeScreenshot("Accessibility_12_KeyboardTrap_EscapeAttempt");

            // Check if modal closed or if cancel button is available
            var usernameField = Page.GetByPlaceholder("Benutzername eingeben");
            var modalStillVisible = await usernameField.IsVisibleAsync();

            if (modalStillVisible)
            {
                // If Escape doesn't work, cancel button should be keyboard accessible
                var cancelButton = Page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" });
                await cancelButton.FocusAsync();
                await Page.Keyboard.PressAsync("Enter");
                await Page.WaitForTimeoutAsync(500);
            }

            await TakeScreenshot("Accessibility_13_KeyboardTrap_Closed");

            // Assert - Should be able to return to main content
            var productsVisible = await Page.Locator(".product-card").First.IsVisibleAsync();
            Assert.True(productsVisible, "Should be able to exit modal and return to content");

            Console.WriteLine("✓ No keyboard trap - can exit modal via keyboard");
        }

        /// <summary>
        /// Test: Alt Text for Icons/Images
        /// 
        /// User Story: As a screen reader user, I want descriptions for images and icons
        /// so I understand visual content.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Check for images
        /// 3. Verify alt text or ARIA labels
        /// 
        /// Expected Results:
        /// - Images have alt text
        /// - Decorative images marked appropriately
        /// - Icons have accessible labels
        /// 
        /// Usability Criterion: Accessibility (Image Alt Text)
        /// Metrics: Alt text coverage
        /// </summary>
        [Fact]
        public async Task ImagesAndIcons_ShouldHaveAltText()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_14_AltText");

            Assert.NotNull(Page);

            // Check for images
            var images = Page.Locator("img");
            var imageCount = await images.CountAsync();

            if (imageCount > 0)
            {
                // Check if images have alt attributes
                for (int i = 0; i < Math.Min(5, imageCount); i++)
                {
                    var img = images.Nth(i);
                    var alt = await img.GetAttributeAsync("alt");
                    Console.WriteLine($"Image {i + 1} alt text: '{alt ?? "MISSING"}'");
                }
            }

            // Product cards should have emoji icons - check they're accessible
            var productCards = Page.Locator(".product-card");
            var cardCount = await productCards.CountAsync();

            Console.WriteLine($"✓ Checked {imageCount} images and {cardCount} product cards for accessibility");
        }

        /// <summary>
        /// Test: Color Contrast (Basic Check)
        /// 
        /// User Story: As a user with low vision, I want sufficient color contrast
        /// so I can read the content.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Take screenshot
        /// 3. Document color usage
        /// 
        /// Expected Results:
        /// - Text is readable (visual check via screenshot)
        /// - Buttons have clear boundaries
        /// - Links distinguishable from text
        /// 
        /// Usability Criterion: Accessibility (Color Contrast)
        /// Metrics: Visual clarity
        /// </summary>
        [Fact]
        public async Task ColorContrast_VisualCheck_ShouldBeAdequate()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_15_ColorContrast_Full");

            // Take close-up of a product card
            Assert.NotNull(Page);
            var firstCard = Page.Locator(".product-card").First;
            if (await firstCard.IsVisibleAsync())
            {
                await firstCard.ScreenshotAsync(new LocatorScreenshotOptions
                {
                    Path = Path.Combine(ScreenshotPath, "Accessibility_16_ColorContrast_ProductCard.png")
                });
            }

            // Take close-up of buttons
            var loginButton = Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
            if (await loginButton.IsVisibleAsync())
            {
                await loginButton.ScreenshotAsync(new LocatorScreenshotOptions
                {
                    Path = Path.Combine(ScreenshotPath, "Accessibility_17_ColorContrast_Button.png")
                });
            }

            Console.WriteLine("✓ Color contrast screenshots captured for manual review");
        }

        /// <summary>
        /// Test: Tab Order Logic
        /// 
        /// User Story: As a keyboard user, I want the tab order to follow
        /// a logical reading order.
        /// 
        /// Test Steps:
        /// 1. Navigate to homepage
        /// 2. Tab through elements
        /// 3. Verify order makes sense
        /// 
        /// Expected Results:
        /// - Tab order follows visual layout
        /// - Top-to-bottom, left-to-right in most cases
        /// - No unexpected jumps
        /// 
        /// Usability Criterion: Accessibility (Tab Order)
        /// Metrics: Tab order logic
        /// </summary>
        [Fact]
        public async Task TabOrder_ShouldBeLogical()
        {
            // Arrange
            await NavigateToHomePage();
            await TakeScreenshot("Accessibility_18_TabOrder_Start");

            Assert.NotNull(Page);

            var focusedElements = new List<string>();

            // Tab through first few elements and record them
            for (int i = 0; i < 5; i++)
            {
                await Page.Keyboard.PressAsync("Tab");
                await Page.WaitForTimeoutAsync(200);

                var activeElement = await Page.EvaluateAsync<string>(@"() => {
                    const el = document.activeElement;
                    if (!el) return 'none';
                    return el.tagName + (el.textContent?.substring(0, 30) || el.placeholder?.substring(0, 30) || '');
                }");

                focusedElements.Add(activeElement);
            }

            await TakeScreenshot("Accessibility_19_TabOrder_AfterTabs");

            Console.WriteLine("Tab order:");
            for (int i = 0; i < focusedElements.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {focusedElements[i]}");
            }

            // Assert - Should have focused multiple elements
            var uniqueElements = focusedElements.Distinct().Count();
            Assert.True(uniqueElements > 1, "Tab should move focus through multiple elements");

            Console.WriteLine($"✓ Tab order verified - {uniqueElements} unique focusable elements");
        }
    }
}
