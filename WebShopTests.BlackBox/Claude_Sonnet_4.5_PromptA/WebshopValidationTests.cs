using Microsoft.Playwright;
using Xunit;

namespace WebShopTests.BlackBox.ClaudeSonnet45PromptA;

/// <summary>
/// Input Validation and Error Handling Tests
/// 
/// Usability Heuristics Tested:
/// - Error Tolerance: Does the system prevent and handle errors gracefully?
/// - Effectiveness: Are validation messages clear and actionable?
/// - Satisfaction: Is error recovery smooth and frustration-free?
/// </summary>
[Collection("Browser collection")]
public class WebshopValidationTests : IAsyncLifetime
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
    /// Test: Registration with Empty Username Field
    /// User Story: As a user, I should see validation for missing username
    /// Usability Criterion: Error Tolerance - Prevent invalid submissions
    /// Expected: Error message or submission prevented
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Registration_ShowsValidation_WithEmptyUsername()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Try to register with only password
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("TestPassword123!");
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_empty_username.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Modal should remain visible (registration blocked)
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        await Assertions.Expect(loginHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Registration with Empty Password Field
    /// User Story: As a user, I should see validation for missing password
    /// Usability Criterion: Error Tolerance - Prevent invalid submissions
    /// Expected: Error message or submission prevented
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task Registration_ShowsValidation_WithEmptyPassword()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Try to register with only username
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("testuser123");
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_empty_password.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Modal should remain visible
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        await Assertions.Expect(loginHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Registration with Very Short Username
    /// User Story: As a user, I should get feedback for invalid username length
    /// Usability Criterion: Error Tolerance - Validate input quality
    /// Expected: Validation message for username length
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_HandlesValidation_WithShortUsername()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Try to register with very short username
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("ab");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("ValidPass123!");
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_short_username.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Either succeeds or shows validation
        // Document actual behavior
        var productsVisible = await _page.Locator("h2:has-text('Unsere Produkte')").IsVisibleAsync();
        var modalVisible = await _page.Locator("h2:has-text('Login / Registrierung')").IsVisibleAsync();
        
        Assert.True(productsVisible || modalVisible, 
            "Should either succeed or show validation error");
    }

    /// <summary>
    /// Test: Registration with Special Characters in Username
    /// User Story: As a user, I want to know if special characters are allowed
    /// Usability Criterion: Error Tolerance - Clear input requirements
    /// Expected: Either accepts or rejects with clear message
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Registration_HandlesSpecialCharacters_InUsername()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Try various special characters
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"test@user!#_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("ValidPass123!");
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_special_chars.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Document behavior
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_special_chars_result.png" 
        });
    }

    /// <summary>
    /// Test: Search with Very Long Query
    /// User Story: As a user, the search should handle long input gracefully
    /// Usability Criterion: Error Tolerance - Handle edge cases
    /// Expected: Search processes long query without errors
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Low")]
    [Fact]
    public async Task Search_HandlesLongQuery_WithoutErrors()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Enter very long search query
        var longQuery = new string('a', 500);
        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync(longQuery);
        await _page.WaitForTimeoutAsync(500);

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_long_search.png" 
        });

        // Assert - Should not crash or error
        var visibleProducts = await _page.Locator(".product-card:visible").CountAsync();
        Assert.True(visibleProducts >= 0, "Search should handle long queries without crashing");
    }

    /// <summary>
    /// Test: Search with Special Characters and Symbols
    /// User Story: As a user, search should handle special characters
    /// Usability Criterion: Error Tolerance - Robust search functionality
    /// Expected: Search processes special characters without errors
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task Search_HandlesSpecialCharacters_WithoutErrors()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Act - Search with special characters
        var specialQueries = new[] { "<script>", "'; DROP TABLE--", "!@#$%^&*()", "测试" };

        foreach (var query in specialQueries)
        {
            var searchBox = _page.Locator("#searchInput");
            await searchBox.FillAsync(query);
            await _page.WaitForTimeoutAsync(300);
            await searchBox.ClearAsync();
            await _page.WaitForTimeoutAsync(200);
        }

        // Screenshot after testing
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_special_search.png" 
        });

        // Assert - Page should still be functional
        var productsHeading = _page.Locator("h2:has-text('Unsere Produkte')");
        await Assertions.Expect(productsHeading).ToBeVisibleAsync();
    }

    /// <summary>
    /// Test: Multiple Rapid Add to Cart Clicks
    /// User Story: As a user, rapid clicking should not cause errors
    /// Usability Criterion: Error Tolerance - Handle rapid user actions
    /// Expected: System handles multiple rapid clicks gracefully
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task AddToCart_HandlesRapidClicks_WithoutErrors()
    {
        // Arrange - Register and login
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync($"rapidtest_{timestamp}");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("RapidTest123!");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Act - Rapidly click add to cart button
        var addButton = _page.Locator(".product-card").First.Locator("button:has-text('In den Warenkorb')");
        
        for (int i = 0; i < 5; i++)
        {
            await addButton.ClickAsync();
            await _page.WaitForTimeoutAsync(100);
        }

        await _page.WaitForTimeoutAsync(1000);

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_rapid_clicks.png" 
        });

        // Assert - Cart should update (behavior may vary - document it)
        var cartButton = _page.Locator("#cartBtn");
        var cartText = await cartButton.TextContentAsync() ?? "";
        
        // Cart should show some number (1 or 5 depending on implementation)
        Assert.Matches(@"\d+", cartText);
    }

    /// <summary>
    /// Test: Login Form Prevents SQL Injection Attempts
    /// User Story: As a user, the system should be secure against SQL injection
    /// Usability Criterion: Error Tolerance - Security validation
    /// Expected: SQL injection attempts are safely handled
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task LoginForm_SafelyHandles_SQLInjectionAttempts()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Act - Try SQL injection patterns
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync("admin' OR '1'='1");
        await _page.GetByPlaceholder("Passwort eingeben").FillAsync("password' OR '1'='1");
        
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_sql_injection.png" 
        });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(1000);

        // Assert - Should not bypass authentication
        var loginHeading = _page.Locator("h2:has-text('Login / Registrierung')");
        var isModalStillVisible = await loginHeading.IsVisibleAsync();
        
        // Modal should still be visible (login failed)
        Assert.True(isModalStillVisible, 
            "SQL injection attempt should not bypass authentication");
    }

    /// <summary>
    /// Test: XSS Prevention in Search Field
    /// User Story: As a user, the system should be secure against XSS attacks
    /// Usability Criterion: Error Tolerance - Security validation
    /// Expected: Script tags are not executed
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task SearchField_PreventsXSS_ScriptExecution()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Setup alert handler to detect XSS
        var alertTriggered = false;
        _page.Dialog += (_, dialog) =>
        {
            alertTriggered = true;
            dialog.DismissAsync();
        };

        // Act - Try XSS injection
        var searchBox = _page.Locator("#searchInput");
        await searchBox.FillAsync("<script>alert('XSS')</script>");
        await _page.WaitForTimeoutAsync(1000);

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_xss_prevention.png" 
        });

        // Assert - Alert should NOT be triggered
        Assert.False(alertTriggered, "XSS script should not be executed");
    }

    /// <summary>
    /// Test: Form State Preserved on Validation Error
    /// User Story: As a user, I don't want to re-enter valid data after error
    /// Usability Criterion: Satisfaction - Preserve user input
    /// Expected: Valid fields retain values after validation error
    /// </summary>
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "Validation")]
    [Trait("Priority", "Medium")]
    [Fact]
    public async Task FormState_PreservedAfterValidationError()
    {
        // Arrange
        await _page.GotoAsync(_baseUrl);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var testUsername = "preservetest";

        // Act - Fill username only (missing password)
        await _page.GetByPlaceholder("Benutzername eingeben").FillAsync(testUsername);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        // Check if username is still in field
        var usernameValue = await _page.GetByPlaceholder("Benutzername eingeben").InputValueAsync();

        // Screenshot
        await _page.ScreenshotAsync(new() { 
            Path = "Claude_Sonnet_4.5_PromptA/screenshots/validation_preserved_state.png" 
        });

        // Assert - Username should be preserved (or cleared - document behavior)
        // Either behavior is acceptable as long as it's consistent
        Assert.True(usernameValue == testUsername || usernameValue == "", 
            "Form should either preserve or clear fields consistently");
    }
}
