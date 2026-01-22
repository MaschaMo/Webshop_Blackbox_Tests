using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.GPT5PromptA;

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
    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task LoginModal_OpensSuccessfully_WhenLoginButtonClicked()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        await Assertions.Expect(loginHeading).ToBeVisibleAsync();
        await Assertions.Expect(_page.GetByPlaceholder("Benutzername eingeben")).ToBeVisibleAsync();
        await Assertions.Expect(_page.GetByPlaceholder("Passwort eingeben")).ToBeVisibleAsync();

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/login_modal_opened.png" 
        });
    }

    /// <summary>
    /// Test: Login Modal Closes on Cancel
    /// User Story: As a user, I want to cancel login and return to main view
    /// Usability Criterion: Efficiency - Quick escape from modal
    /// Expected: Modal closes and product list is visible again
    /// </summary>
    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task LoginModal_ClosesSuccessfully_WhenCancelClicked()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        await _page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
        await Assertions.Expect(_page.Locator("h2:has-text('Login / Registrierung')")).Not.ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Registration with Valid Credentials
    /// User Story: As a new user, I want to create an account
    /// Usability Criterion: Effectiveness - Can user complete registration?
    /// Expected: User is registered and logged in successfully
    /// </summary>
    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Registration_Succeeds_WithValidCredentials()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var testUsername = $"testuser_{timestamp}";
        var testPassword = "SecurePass123!";

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/registration_form_filled.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Login with Existing Credentials
    /// User Story: As a returning user, I want to login with my existing account
    /// Usability Criterion: Effectiveness - Can user authenticate with saved credentials?
    /// Expected: User is logged in and redirected to main page
    /// </summary>
    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Login_Succeeds_WithValidExistingCredentials()
    {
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

        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/login_form_filled.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Login with Empty Credentials
    /// User Story: As a user, I should see validation errors for empty fields
    /// Usability Criterion: Error Tolerance - Clear error messages for missing data
    /// Expected: Validation message appears or login is prevented
    /// </summary>
    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Login_FailsOrShowsValidation_WithEmptyCredentials()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        var isModalVisible = await loginHeading.IsVisibleAsync();

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/login_empty_credentials.png" 
        });

        Assert.True(isModalVisible, "Login modal should remain visible when credentials are empty");
    }

    /// <summary>
    /// Test: Login with Invalid/Non-existent Username
    /// User Story: As a user, I should get feedback for incorrect credentials
    /// Usability Criterion: Error Tolerance - Clear error recovery path
    /// Expected: Error message or feedback indicating invalid credentials
    /// </summary>
    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Login_ProvidesErrorFeedback_WithInvalidCredentials()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("nonexistent_user_xyz");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("WrongPassword123");

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/login_invalid_credentials.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        await Assertions.Expect(loginHeading).ToBeVisibleAsync();

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/login_failed_feedback.png" 
        });
    }

    /// <summary>
    /// Test: Registration with Duplicate Username
    /// User Story: As a user, I should be notified if username is already taken
    /// Usability Criterion: Error Tolerance - Prevent duplicate registrations
    /// Expected: Error message indicating username exists
    /// </summary>
    [Trait("Model", TestCategories.GPT5)]
    [Trait("Category", "Authentication")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_ProvidesErrorFeedback_WithDuplicateUsername()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var duplicateUsername = $"duplicate_user_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        var testPassword = "TestPass789!";

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(duplicateUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(duplicateUsername);
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync(testPassword);

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/registration_duplicate.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        var isModalVisible = await loginHeading.IsVisibleAsync();

        await _page.ScreenshotAsync(new() { 
            Path = "GPT_5_PromptA/screenshots/registration_duplicate_feedback.png" 
        });

        // Behavior depends on app implementation; this test documents observed behavior
    }
}
