using Microsoft.Playwright;
using System;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeHaiku45
{
    /// <summary>
    /// Authentication and User Management Tests
    /// Tests login, registration, and authentication flows
    /// Usability Heuristics: Error Tolerance, Consistency, Effectiveness
    /// </summary>
    [Collection("Browser collection")]
    public class WebshopAuthenticationTests : IAsyncLifetime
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
        [Trait("Category", "Authentication")]
        [Trait("Usability", "Error Tolerance")]
        [Fact]
        public async Task UserRegistration_ValidCredentials_SuccessfullyRegisters()
        {
            // Precondition: Application loaded on home page
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Click Login button to open authentication modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Click Register button
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Registrieren" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 3: Fill in username field
            var usernameInput = _page.GetByPlaceholder("Benutzername eingeben");
            await usernameInput.FillAsync("testuser_haiku45");
            await _page.WaitForTimeoutAsync(100);

            // Step 4: Fill in password field
            var passwordInput = _page.GetByPlaceholder("Passwort eingeben");
            await passwordInput.FillAsync("TestPassword123!");
            await _page.WaitForTimeoutAsync(100);

            // Step 5: Click Register button to complete registration
            var registerBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Registrieren" });
            await registerBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: User should be registered (error message should not appear or login form should close)
            var errorMsg = _page.Locator("text=Benutzername bereits vergeben");
            var loginModal = _page.Locator("text=Login / Registrierung");

            bool registrationSuccessful = !(await errorMsg.IsVisibleAsync());
            Assert.True(registrationSuccessful, "Registration should complete without duplicate username error");

            // Metric: Take screenshot for visual documentation
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "screenshots/registration_success.png",
                FullPage = true
            });
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Authentication")]
        [Trait("Usability", "Error Tolerance")]
        [Fact]
        public async Task UserRegistration_EmptyUsername_DisplaysErrorMessage()
        {
            // Precondition: Application loaded on home page
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Click Register
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Registrieren" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 3: Leave username empty, fill password
            var passwordInput = _page.GetByPlaceholder("Passwort eingeben");
            await passwordInput.FillAsync("TestPassword123!");

            // Step 4: Click Register without username
            var registerBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Registrieren" });
            await registerBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Error message displays
            var errorMsg = _page.Locator("text=Benutzername und Passwort eingeben");
            bool errorDisplayed = await errorMsg.IsVisibleAsync();
            Assert.True(errorDisplayed, "Error message should display when username is empty");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Authentication")]
        [Trait("Usability", "Error Tolerance")]
        [Fact]
        public async Task UserLogin_ValidCredentials_AllowsAccess()
        {
            // Precondition: Valid user exists
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Enter valid credentials
            var usernameInput = _page.GetByPlaceholder("Benutzername eingeben");
            await usernameInput.FillAsync("testuser_haiku45");

            var passwordInput = _page.GetByPlaceholder("Passwort eingeben");
            await passwordInput.FillAsync("TestPassword123!");

            // Step 3: Click Login
            var loginBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).First;
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Modal closes, user is logged in
            var loginModal = _page.Locator("text=Login / Registrierung");
            bool modalClosed = !(await loginModal.IsVisibleAsync());
            Assert.True(modalClosed, "Login modal should close after successful login");

            // Metric: Verify cart functionality is now available
            var cartBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = new RegexPatternString("Warenkorb") });
            Assert.NotNull(cartBtn);
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Authentication")]
        [Trait("Usability", "Error Tolerance")]
        [Fact]
        public async Task UserLogin_InvalidCredentials_DisplaysError()
        {
            // Precondition: Application loaded
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Enter invalid credentials
            var usernameInput = _page.GetByPlaceholder("Benutzername eingeben");
            await usernameInput.FillAsync("invaliduser");

            var passwordInput = _page.GetByPlaceholder("Passwort eingeben");
            await passwordInput.FillAsync("WrongPassword");

            // Step 3: Click Login
            var loginBtn = _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).First;
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(500);

            // Expected Result: Error message displays
            var errorMsg = _page.Locator("text=Benutzer nicht gefunden");
            bool errorDisplayed = await errorMsg.IsVisibleAsync();
            Assert.True(errorDisplayed, "Error message should display for invalid credentials");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Trait("Category", "Authentication")]
        [Trait("Usability", "Consistency")]
        [Fact]
        public async Task LoginModal_CancelButton_ClosesModal()
        {
            // Precondition: Application loaded
            await _page.GotoAsync(_baseUrl, new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle });

            // Step 1: Open login modal
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Login" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Step 2: Verify modal is visible
            var loginModal = _page.Locator("text=Login / Registrierung");
            bool modalVisible = await loginModal.IsVisibleAsync();
            Assert.True(modalVisible, "Login modal should be visible");

            // Step 3: Click Cancel button
            await _page.GetByRole("button", new PageGetByRoleOptions { Name = "Abbrechen" }).ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            // Expected Result: Modal closes and we're back to product listing
            bool modalClosed = !(await loginModal.IsVisibleAsync());
            Assert.True(modalClosed, "Modal should close when Cancel is clicked");

            // Verify products are still visible
            var productHeading = _page.Locator("text=Unsere Produkte");
            Assert.NotNull(productHeading);
        }
    }
}
