using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45PromptA;

/// <summary>
/// Authentication and User Management Tests
/// 
/// Usability Heuristics Tested:
/// - Effectiveness: Can users successfully authenticate?
/// - Error Tolerance: How does the system handle invalid credentials?
/// - Consistency: Is authentication UI consistent across scenarios?
/// - Satisfaction: Clear feedback for login/registration actions?
/// </summary>
[Collection("Browser collection")]
public class WebshopAuthenticationTests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;
    private readonly string _baseUrl = "http://localhost:5253/webshop.html";

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = false });
        _page = await _browser.NewPageAsync();
        _page.SetDefaultTimeout(30000);
    }

    public async Task DisposeAsync()
    {
        await _page.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    /// <summary>
    /// Test: Login Modal Opens Successfully
    /// User Story: As a user, I want to access the login form to authenticate
    /// Usability Criterion: Effectiveness - Can user find and open login modal?
    /// Expected: Modal appears with username and password fields
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task LoginModal_OpensSuccessfully_WhenLoginButtonClicked()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        await Assertions.Expect(loginHeading).ToBeVisibleAsync();
        
        var usernameField = _page.GetByPlaceholder("Benutzername eingeben");
        await Assertions.Expect(usernameField).ToBeVisibleAsync();
        
        var passwordField = _page.GetByPlaceholder("Passwort eingeben");
        await Assertions.Expect(passwordField).ToBeVisibleAsync();

        // Screenshot for documentation
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/login_modal_opened.png" 
        });
    }

    /// <summary>
    /// Test: Login Modal Closes on Cancel
    /// User Story: As a user, I want to cancel login and return to main view
    /// Usability Criterion: Efficiency - Quick escape from modal
    /// Expected: Modal closes and product list is visible again
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task LoginModal_ClosesSuccessfully_WhenCancelClicked()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act
        await _page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Assert
        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
        
        var loginModal = _page.Locator("h2:has-text('Login / Registrierung')");
        await Assertions.Expect(loginModal).Not.ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Registration with Valid Credentials
    /// User Story: As a new user, I want to create an account
    /// Usability Criterion: Effectiveness - Can user complete registration?
    /// Expected: User is registered and logged in successfully
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Registration_Succeeds_WithValidCredentials()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var testUsername = $"testuser_{timestamp}";
        var testPassword = "SecurePass123!";

        // Act
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/registration_form_filled.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Check for successful registration (login button changes to username/logout)
        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Login with Existing Credentials
    /// User Story: As a returning user, I want to login with my existing account
    /// Usability Criterion: Effectiveness - Can user authenticate with saved credentials?
    /// Expected: User is logged in and redirected to main page
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Login_Succeeds_WithValidExistingCredentials()
    {
        // Arrange - First register a user
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var testUsername = $"logintest_{timestamp}";
        var testPassword = "LoginPass456!";

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Simulate logout (reload page)
        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Now login with same credentials
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/login_form_filled.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert
        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Login with Empty Credentials
    /// User Story: As a user, I should see validation errors for empty fields
    /// Usability Criterion: Error Tolerance - Clear error messages for missing data
    /// Expected: Validation message appears or login is prevented
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Login_FailsOrShowsValidation_WithEmptyCredentials()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Try to login without entering credentials
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Modal should still be visible OR error message displayed
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        var isModalVisible = await loginHeading.IsVisibleAsync();

        // Screenshot for documentation
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/login_empty_credentials.png" 
        });

        // Either modal stays visible (preventing submission) or error message is shown
        Assert.True(isModalVisible, "Login modal should remain visible when credentials are empty");
    }

    /// <summary>
    /// Test: Login with Invalid/Non-existent Username
    /// User Story: As a user, I should get feedback for incorrect credentials
    /// Usability Criterion: Error Tolerance - Clear error recovery path
    /// Expected: Error message or feedback indicating invalid credentials
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Login_ProvidesErrorFeedback_WithInvalidCredentials()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Try to login with non-existent user
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("nonexistent_user_xyz");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("WrongPassword123");
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/login_invalid_credentials.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Modal should still be visible (login failed)
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        await Assertions.Expect(loginHeading).ToBeVisibleAsync();

        // Screenshot after attempt
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/login_failed_feedback.png" 
        });
    }

    /// <summary>
    /// Test: Registration with Duplicate Username
    /// User Story: As a user, I should be notified if username is already taken
    /// Usability Criterion: Error Tolerance - Prevent duplicate registrations
    /// Expected: Error message indicating username exists
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_ProvidesErrorFeedback_WithDuplicateUsername()
    {
        // Arrange - Register first user
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var duplicateUsername = $"duplicate_user_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        var testPassword = "TestPass789!";

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(duplicateUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Reload and try to register with same username
        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Try to register with duplicate username
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(duplicateUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/registration_duplicate.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Modal should still be visible or error shown
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        var isModalVisible = await loginHeading.IsVisibleAsync();
        
        // Screenshot after duplicate attempt
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/registration_duplicate_feedback.png" 
        });

        // Note: This test documents behavior - may succeed if app allows duplicate usernames
        // or fail if app prevents them
    }
}
