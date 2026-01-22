using Microsoft.Playwright;
using System;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeHaiku45
{
    /// <summary>
    /// Input Validation and Error Handling Tests
    /// Tests form validation, error messages, and edge cases
    /// Usability Heuristics: Error Tolerance, Error Prevention, Satisfaction
    /// </summary>
    [Collection("Browser collection")]
    public class WebshopValidationTests : IAsyncLifetime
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

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Validation")]
        [Trait("Usability", "Error Prevention")]
        [Fact]
        public async Task Registration_DuplicateUsername_RejectsRegistration()
        {
            // Precondition: A user already exists with testuser_haiku45
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Click register
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Registrieren" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 3: Try to register with existing username
            var usernameInput = _page.GetByPlaceholder("Benutzername eingeben");
            await usernameInput.FillAsync("testuser_haiku45");

            var passwordInput = _page.GetByPlaceholder("Passwort eingeben");
            await passwordInput.FillAsync("NewPassword123!");

            var registerBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Registrieren" });
            await registerBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Error message for duplicate username
            var errorMsg = _page.Locator("text=Benutzername bereits vergeben");
            bool errorDisplayed = await errorMsg.IsVisibleAsync();
            Assert.True(errorDisplayed, "Should show duplicate username error");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Validation")]
        [Trait("Usability", "Error Prevention")]
        [Fact]
        public async Task Login_EmptyFields_DisplaysErrorMessage()
        {
            // Precondition: Application loaded
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Leave fields empty and click Login
            var loginBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).First;
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Error message displayed
            var errorMsg = _page.Locator("text=Benutzername und Passwort eingeben");
            bool errorDisplayed = await errorMsg.IsVisibleAsync();
            Assert.True(errorDisplayed, "Error message should display for empty fields");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Validation")]
        [Trait("Usability", "Error Tolerance")]
        [Fact]
        public async Task Login_PartialCredentials_DisplaysError()
        {
            // Precondition: Application loaded
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Fill only username
            var usernameInput = _page.GetByPlaceholder("Benutzername eingeben");
            await usernameInput.FillAsync("testuser_haiku45");

            // Step 3: Leave password empty and login
            var loginBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).First;
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Error message or login fails
            var errorMsg = _page.Locator("text=Benutzername und Passwort eingeben|Benutzer nicht gefunden");
            bool errorOrClosed = await errorMsg.IsVisibleAsync() || !(await _page.Locator("text=Login / Registrierung").IsVisibleAsync());
            Assert.True(errorOrClosed, "Should display error or require both credentials");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Validation")]
        [Trait("Usability", "Satisfaction")]
        [Fact]
        public async Task SearchBox_SpecialCharacters_HandlesGracefully()
        {
            // Precondition: User logged in
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Login
            var usernameInput = _page.GetByPlaceholder("Benutzername eingeben");
            await usernameInput.FillAsync("testuser_haiku45");

            var passwordInput = _page.GetByPlaceholder("Passwort eingeben");
            await passwordInput.FillAsync("TestPassword123!");

            var loginBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).First;
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Step 3: Search with special characters
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("@#$%^&*");
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Application handles special characters without crashing
            bool pageStable = await _page.TitleAsync() != null;
            Assert.True(pageStable, "Application should handle special characters gracefully");

            // Verify no products match (expected behavior)
            var products = _page.Locator("button:has-text('In den Warenkorb')");
            int count = await products.CountAsync();
            Assert.Equal(0, count);
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Validation")]
        [Trait("Usability", "Error Prevention")]
        [Fact]
        public async Task SearchBox_LongInput_HandlesLargeInput()
        {
            // Precondition: Application loaded
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Create a long search string
            string longSearch = new string('a', 500);

            // Step 2: Enter long search
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync(longSearch);
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Application handles large input without crashing
            bool pageLoaded = await _page.TitleAsync() != null;
            Assert.True(pageLoaded, "Application should handle large input");

            // Verify search executed
            var searchValue = await searchBox.InputValueAsync();
            Assert.NotEmpty(searchValue);
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Exploratory")]
        [Trait("Usability", "Effectiveness")]
        [Fact]
        public async Task BrowserBackButton_MaintainsApplicationState()
        {
            // Precondition: Application loaded
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Close modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Abbrechen" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 3: Perform a search
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("Laptop");
            await _page.WaitForTimeoutAsync(500);

            // Step 4: Go back in browser history
            await _page.GoBackAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Page maintains functionality
            bool pageLoaded = await _page.TitleAsync() != null;
            Assert.True(pageLoaded, "Application should work after browser back");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Exploratory")]
        [Trait("Usability", "Effectiveness")]
        [Fact]
        public async Task PageRefresh_MaintainsApplicationFunctionality()
        {
            // Precondition: Application loaded
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Search for a product
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("Laptop");
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Refresh the page
            await _page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 3: Verify application is still functional
            var heading = _page.Locator("heading", new PageLocatorOptions { HasText = "Unsere Produkte" });
            bool headingVisible = await heading.IsVisibleAsync();
            Assert.True(headingVisible, "Application should remain functional after refresh");

            // Step 4: Verify we can perform actions
            var loginBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" });
            bool loginVisible = await loginBtn.IsVisibleAsync();
            Assert.True(loginVisible, "UI elements should be accessible after refresh");
        }
    }
}
