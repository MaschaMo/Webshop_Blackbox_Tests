# Test Configuration for Claude Haiku 4.5

## Application Configuration

### Base URL
```
http://localhost:5253/webshop.html
```

### Test User Credentials
- Username: `testuser_haiku45`
- Password: `TestPassword123!`

## Playwright Configuration

### Browser Settings
```csharp
BrowserLaunchOptions
{
    Headless = false,      // Show browser during tests
    SlowMo = 100           // Slow down actions by 100ms for clarity
}
```

### Page Configuration
```csharp
_page.SetDefaultTimeout(30000);  // 30 second timeout
```

### Navigation Waits
```csharp
new NavigationWaitUntilOptions { WaitUntil = WaitUntilState.NetworkIdle }
```

## Test Collection

All tests run in the collection:
```
"Browser collection"
```

This ensures proper browser instance management and cleanup.

## Test Framework

- **Framework**: xUnit
- **.NET Version**: 9.0
- **Async Support**: Full async/await pattern

## Test Lifecycle

### Per Test
1. `InitializeAsync()` - Create browser instance
2. Test execution - Run test scenario
3. `DisposeAsync()` - Close browser instance

### Browser Instance
- Fresh instance per test
- Headless mode: OFF (shows browser)
- SlowMo: 100ms (visual clarity)

## Timeout Configuration

| Action | Timeout |
|--------|---------|
| Page Load | 30s |
| Element Wait | 30s |
| Navigation | Default (30s) |
| Interactive Wait | 300-500ms |

## Assertion Strategy

Tests verify:
1. **Visibility** - Element is visible on page
2. **Interactivity** - Element is clickable
3. **Content** - Text/value matches expected
4. **State** - Application state is correct
5. **Performance** - Actions complete in expected time

## Wait Strategies

### Explicit Waits
```csharp
await _page.WaitForTimeoutAsync(300);  // Fixed wait
await _page.WaitForSelectorAsync(selector);  // Element wait
```

### Implicit Waits
```csharp
await _page.GotoAsync(url, new NavigationWaitUntilOptions 
{ 
    WaitUntil = WaitUntilState.NetworkIdle 
});
```

## Screenshot Configuration

### Generated Screenshots
- **Path Format**: `screenshots/{test_name}.png`
- **Full Page**: Yes (includes scroll content)
- **Format**: PNG

### Screenshot Triggers
- Successful completion
- Error scenarios
- Performance measurements
- Key state changes

## Error Handling

Tests capture:
- Exception messages
- Error dialog text
- Validation messages
- Navigation failures

## Performance Metrics

Measured in tests:
- Page load time
- Search response time
- Cart update time
- Button click response
- Form submission time

## Test Data Management

### Dynamic User Creation
- Unique usernames generated using `Guid.NewGuid()`
- Prevents duplicate username conflicts
- Example: `valid_user_abc12345`

### Reusable Test User
- Predefined: testuser_haiku45
- Used for login tests
- Password: TestPassword123!

## Environment Requirements

### System Requirements
- Windows 10 or later
- 4GB RAM minimum
- 500MB disk space for browsers

### Software Requirements
- .NET 9.0 SDK
- Visual Studio 2022 (optional)
- Browser (Chromium downloaded by Playwright)

## Test Isolation

Each test:
- Gets fresh browser instance
- Independent of other tests
- Own session/cookies
- Clean state

## Debugging

### Enable Verbose Logging
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Enable Browser Debug
Set in InitializeAsync:
```csharp
_browser = await _playwright.Chromium.LaunchAsync(new BrowserLaunchOptions
{
    Headless = false,
    SlowMo = 500,  // Increased for debugging
    DevTools = true
});
```

## CI/CD Configuration

For continuous integration:
```bash
# Headless mode for CI
Headless = true,
SlowMo = 0  # No slowdown needed
```

## Test Categorization

### By Model
- Trait: `Model` = `TestCategories.ClaudeHaiku45`

### By Category Type
- `Authentication` - Login/Registration
- `Positive Scenario` - Happy path tests
- `Error Prevention` - Validation tests
- `Navigation` - Navigation flow
- `UI/UX` - Interface tests
- `Forms` - Form validation
- `Performance` - Performance metrics
- `Validation` - Input validation
- `Exploratory` - Exploratory testing

### By Usability Heuristic
- `Effectiveness` - Task completion
- `Efficiency` - Performance
- `Error Prevention` - Error handling
- `Error Tolerance` - Error recovery
- `Consistency` - UI consistency
- `Satisfaction` - User satisfaction

## Selector Best Practices

### Preferred Order
1. **Text/Role based**: `GetByRole()`, `GetByText()`
2. **Semantic**: `GetByLabel()`, `GetByPlaceholder()`
3. **Test ID**: `GetByTestId()` (if available)
4. **CSS Selectors**: Last resort

### Example Selectors Used
```csharp
// Good: Role-based
GetByRole("button", new PageGetByRoleOptions { Name = "Login" })

// Good: Placeholder-based
GetByPlaceholder("🔍 Produkte suchen...")

// Good: Text-based
Locator("text=Login / Registrierung")

// Avoid: CSS selector
Locator("div.form-group input")
```

## Known Limitations

1. **Checkout Flow**: Not testable (button not visible)
2. **Logout**: No logout button visible
3. **Product Details**: No detail page visible
4. **Mobile Emulation**: Viewport set but not full mobile testing
5. **Accessibility**: Basic testing only

## Configuration Files

### Test Project File (.csproj)
Located in WebShopTests.BlackBox project directory.

### Namespace
```csharp
namespace WebShopTests.BlackBox.ClaudeHaiku45
```

### Dependencies
- Microsoft.Playwright
- xunit
- xunit.runner.visualstudio

---

**Configuration Version**: 1.0  
**Last Updated**: January 21, 2026
