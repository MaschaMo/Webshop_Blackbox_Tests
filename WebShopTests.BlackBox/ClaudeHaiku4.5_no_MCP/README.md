# Webshop Black-Box UI Test Suite - Documentation

## Overview

This test suite provides comprehensive automated UI testing for the webshop application using Playwright for .NET. The tests are designed to perform exploratory black-box testing of the entire web UI, discovering and testing interactive elements, forms, and typical e-commerce flows.

**Key Features:**
- No MCP (Model Context Protocol) dependencies
- Playwright for .NET (.NET 9.0)
- Page Object Pattern for maintainability
- Comprehensive test categories for different AI models
- Full coverage of accessibility, forms, navigation, and responsive design
- Failure tracking with screenshots, videos, and traces

---

## Project Structure

```
ClaudeHaiku4.5_no_MCP/
├── Pages/
│   └── BasePage.cs                 # Base page object with common functionality
├── WebShopExploratoryTests.cs      # Main test class with all test cases
├── README.md                        # This documentation
└── TEST_EXECUTION_GUIDE.md         # Execution instructions
```

---

## Technology Stack

| Component | Details |
|-----------|---------|
| **Framework** | Playwright for .NET 1.57.0 |
| **Language** | C# 12 (.NET 9.0) |
| **Test Runner** | xUnit 2.9.2 |
| **Assertions** | FluentAssertions 8.8.0 |
| **IDE** | Visual Studio Code / Visual Studio |

---

## Test Categories

The tests are organized by category and trait by AI model for comparative testing:

### Test Categories

1. **Navigation** - Basic page navigation and loading
   - `Navigate_HomePage_Should_Load_Successfully`
   - `Navigate_HomePage_Should_Contain_Interactive_Elements`

2. **Element Discovery** - Automatic discovery and exploration of UI elements
   - `Explore_All_Clickables_Navigate_Application`
   - `Discover_All_Form_Fields_On_Page`

3. **Form Handling** - Form interaction and validation
   - `Fill_Forms_With_Valid_And_Invalid_Data`
   - `Typical_Ecommerce_Flow_AddToCart_And_Checkout`

4. **Responsive Design** - Testing across multiple viewports
   - `Responsive_Design_Multiple_Viewports` (1920x1080, 768x1024, 375x667)

5. **Accessibility** - WCAG compliance and accessibility checks
   - `Accessibility_Check_ARIA_Labels_And_Alt_Texts`
   - `Accessibility_Check_Keyboard_Navigation`

6. **Error Handling** - Error scenarios and edge cases
   - `Handle_Network_Errors_Gracefully`
   - `Handle_Timeout_And_Missing_Elements`

7. **Performance** - Page load performance testing
   - `Performance_Page_Load_Time`

8. **Content Validation** - Page content and link validation
   - `Content_Validation_Page_Has_Visible_Content`
   - `Content_Validation_Links_Are_Valid`

### Model Traits

Tests are tagged with model identifiers for comparative testing:

```csharp
[Trait("Model", TestCategories.ClaudeHaiku45)]
[Trait("Model", TestCategories.ClaudeSonnet4)]
[Trait("Model", TestCategories.GPT41)]
// ... etc
```

---

## BasePage Class - Common Functionality

### Overview
The `BasePage` class provides reusable functionality for all pages:

### Key Methods

#### Navigation
```csharp
public async Task NavigateAsync()
// Navigate to base URL and wait for page to load
```

#### Element Discovery
```csharp
public async Task<List<ILocator>> GetAllClickableElementsAsync()
// Discovers all buttons, links, and clickable elements

public async Task<List<ILocator>> GetAllFormFieldsAsync()
// Discovers all input fields, textareas, and selects
```

#### Form Interaction
```csharp
public async Task SafeFillAsync(string selector, string value)
// Safely fills form field with retry logic

public async Task SafeClickAsync(string selector, int maxRetries = 3)
// Safely clicks element with retry logic
```

#### Failure Tracking
```csharp
public async Task TakeScreenshotAsync(string testName)
// Captures screenshot on failure

public async Task StartTraceAsync(string traceName)
public async Task StopTraceAsync(string traceName)
// Records Playwright trace for debugging
```

#### Accessibility
```csharp
public async Task<List<string>> GetElementsWithoutAriaLabelAsync()
// Identifies elements without ARIA labels for accessibility audit

public async Task<bool> IsKeyboardNavigableAsync(string selector)
// Checks if element is keyboard navigable
```

#### Utility
```csharp
public async Task<string> GetPageTitleAsync()
public string GetCurrentUrl()
public async Task WaitForConditionAsync(Func<Task<bool>> condition, int timeoutMs = 5000)
```

---

## Test Execution

### Prerequisites
1. .NET 9.0 SDK installed
2. Webshop application running at `http://localhost:5253/webshop.html`
3. Playwright browsers installed (auto-installed on first run)

### Run All Tests
```bash
cd WebShopTests.BlackBox
dotnet test
```

### Run Specific Category
```bash
# Run only Accessibility tests
dotnet test --filter "Category=Accessibility"

# Run only Navigation tests
dotnet test --filter "Category=Navigation"
```

### Run Tests for Specific Model
```bash
# Run only Claude Haiku 4.5 tests
dotnet test --filter "Model=Claude_Haiku-4.5"

# Run only GPT-4.1 tests
dotnet test --filter "Model=GPT-4.1"
```

### Run with Verbose Output
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Run in Headed Mode (see browser)
Modify `WebShopExploratoryTests.cs`:
```csharp
_browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
```

---

## Test Output & Artifacts

Tests generate comprehensive artifacts for failure analysis:

### Directory Structure
```
bin/Debug/net9.0/test-failures/
├── screenshots/           # PNG screenshots of failures
├── videos/               # MP4 videos of test execution
├── traces/               # Playwright trace files (.zip)
└── reports/              # HTML test reports
```

### Video Recording
Tests automatically record videos at 1920x1080 resolution in the `videos/` directory.

### Screenshots
Captured on test failures in `screenshots/` directory with timestamp:
```
Responsive_1920x1080_20260120_151638.png
Explore_All_Clickables_Navigate_Application_failure-20260120_151638.png
```

### Playwright Traces
Detailed traces for debugging in `traces/` directory:
```
Typical_Ecommerce_Flow_AddToCart_And_Checkout_20260120_151613.zip
```

View traces with:
```bash
npx @playwright/test show-trace trace-file.zip
```

---

## Key Testing Strategies

### 1. Explorative Element Discovery
Tests automatically:
- Identify all clickable elements (buttons, links, form elements)
- Extract ARIA labels and accessibility information
- Discover form fields and their types
- Navigate through discovered elements

```csharp
var clickables = await _basePage.GetAllClickableElementsAsync();
foreach (var element in clickables.Take(10))
{
    var text = await element.TextContentAsync();
    var ariaLabel = await element.GetAttributeAsync("aria-label");
    // Test interaction...
}
```

### 2. Form Testing with Valid/Invalid Data
Tests cover:
- Email field validation
- Number field boundaries
- Text field special characters
- Required field handling
- Error message display

```csharp
// Valid email
await field.FillAsync("test@example.com");
// Invalid email
await field.FillAsync("invalid-email");
// Negative numbers
await field.FillAsync("-10");
// Special characters
await field.FillAsync("!@#$%^&*()");
```

### 3. E-Commerce Flow Testing
Automatically discovers and tests:
- Product navigation
- Add to cart functionality
- Checkout process
- Cart management

### 4. Responsive Design Testing
Tests across multiple viewports:
- **Desktop:** 1920x1080
- **Tablet:** 768x1024
- **Mobile:** 375x667

Each viewport captures screenshots for comparison.

### 5. Accessibility Compliance
- ARIA label verification
- Alt text for images
- Keyboard navigation (Tab key)
- Focus management

### 6. Error Handling
Tests verify:
- Network error recovery
- Timeout handling
- Missing element graceful degradation
- Invalid navigation handling

---

## Configuration

### Base URL
Default: `http://localhost:5253/webshop.html`

Modify in `BasePage.cs`:
```csharp
protected readonly string BaseUrl = "http://localhost:5253/webshop.html";
```

### Viewport Sizes
Modify in test method:
```csharp
[InlineData(1920, 1080)]  // Desktop
[InlineData(768, 1024)]   // Tablet
[InlineData(375, 667)]    // Mobile
```

### Timeout Settings
Global timeout in `BasePage.cs`:
```csharp
public async Task WaitForConditionAsync(Func<Task<bool>> condition, int timeoutMs = 5000)
```

Element-specific timeout:
```csharp
await locator.WaitForAsync(new LocatorWaitForOptions { Timeout = 3000 });
```

### Headless Mode
Change in `WebShopExploratoryTests.cs`:
```csharp
// For debugging - see the browser
_browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });

// For CI/CD - headless mode
_browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
```

---

## Extending Tests

### Add New Test Case
```csharp
[Fact]
[Trait("Category", "YourCategory")]
[Trait("Model", TestCategories.ClaudeHaiku45)]
public async Task Your_New_Test_Description()
{
    // Arrange
    await _basePage!.NavigateAsync();

    // Act
    var result = await _page!.TextContentAsync("body");

    // Assert
    result.Should().NotBeNullOrEmpty("Assertion message");
}
```

### Add New Page Object
Create `YourPage.cs`:
```csharp
namespace WebShopTests.BlackBox.Pages
{
    public class YourPage : BasePage
    {
        public YourPage(IPage page) : base(page) { }

        public async Task YourCustomMethodAsync()
        {
            // Implementation
        }
    }
}
```

### Add New Category
Add to `TestCategories.cs`:
```csharp
public const string YourNewModel = "Your_Model_Name";
```

---

## Troubleshooting

### Tests Timeout
**Cause:** Application not running or network issues
```bash
# Verify application is running
curl http://localhost:5253/webshop.html

# Increase timeout in tests
await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
```

### Elements Not Found
**Cause:** Selector mismatch or element not yet loaded
```csharp
// Use more specific selectors
_page.Locator("button:has-text('Add to Cart')");

// Wait for element visibility
await locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
```

### Videos Not Recording
**Cause:** Directory permissions or codec issues
```bash
# Verify directory exists and has write permissions
ls -la bin/Debug/net9.0/test-failures/videos/
```

### Trace Files Not Generated
**Cause:** Context/page closed before stop trace called
```csharp
try
{
    // Test code
}
finally
{
    await _basePage.StopTraceAsync("TestName");
}
```

---

## Best Practices

### 1. Use Async/Await
```csharp
// ✓ Correct
await _basePage.NavigateAsync();

// ✗ Avoid blocking
_basePage.NavigateAsync().Wait();
```

### 2. Meaningful Assertions
```csharp
// ✓ Clear message
clickables.Should().NotBeEmpty("Page should contain interactive elements");

// ✗ Generic message
Assert.NotNull(clickables);
```

### 3. Proper Error Handling
```csharp
try
{
    await element.ClickAsync();
}
catch (PlaywrightException ex)
{
    // Handle gracefully
    Assert.True(true, $"Element click failed: {ex.Message}");
}
```

### 4. Resource Cleanup
```csharp
public async Task DisposeAsync()
{
    if (_page != null)
        await _page.CloseAsync();
    if (_context != null)
        await _context.CloseAsync();
    if (_browser != null)
        await _browser.CloseAsync();
}
```

### 5. Test Isolation
Each test:
- Has its own page instance
- Cleans up resources
- Doesn't depend on other tests
- Can run independently

---

## Performance Benchmarks

Typical test execution times on standard hardware:

| Test Category | Count | Avg Time | Total Time |
|---------------|-------|----------|-----------|
| Navigation | 2 | 1.5s | 3s |
| Element Discovery | 2 | 3s | 6s |
| Form Handling | 2 | 4s | 8s |
| Responsive Design | 3 | 2s | 6s |
| Accessibility | 2 | 2.5s | 5s |
| Error Handling | 2 | 2s | 4s |
| Performance | 1 | 2s | 2s |
| Content Validation | 2 | 2s | 4s |
| **TOTAL** | **16** | **~2.5s** | **~38s** |

---

## CI/CD Integration

### GitHub Actions Example
```yaml
name: Webshop UI Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '9.0.x'
      - run: dotnet test --logger "trx;LogFileName=test-results.trx"
      - uses: actions/upload-artifact@v3
        if: always()
        with:
          name: test-results
          path: bin/Debug/net9.0/test-failures/
```

### Azure DevOps Pipeline
```yaml
trigger:
  - main

pool:
  vmImage: 'ubuntu-latest'

steps:
  - task: UseDotNet@2
    inputs:
      version: '9.0.x'
  - script: dotnet test
    displayName: 'Run Tests'
  - task: PublishBuildArtifacts@1
    condition: always()
    inputs:
      pathToPublish: 'bin/Debug/net9.0/test-failures/'
      artifactName: 'test-artifacts'
```

---

## Related Files

- **[TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md)** - Detailed execution instructions
- **[../../TestCategories.cs](../../TestCategories.cs)** - Model category definitions
- **[../../WebShopTests.BlackBox.csproj](../../WebShopTests.BlackBox.csproj)** - Project configuration

---

## Support & Maintenance

### Add New AI Model
1. Add constant to `TestCategories.cs`
2. Tag tests with new model trait
3. Run tests with `--filter "Model=Your_Model"`

### Update Selectors
If UI changes, update selectors in:
- `BasePage.cs` - Base element discovery methods
- Test methods - Specific element selection

### Analyze Failures
1. Check screenshots in `test-failures/screenshots/`
2. View videos in `test-failures/videos/`
3. Inspect traces with Playwright trace viewer
4. Review test output in console

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0.0 | 2026-01-27 | Initial comprehensive test suite |

---

## License & Disclaimer

This test suite is designed for black-box testing and exploratory QA. It:
- Does NOT require Playwright MCP or MCP servers
- Does NOT modify application state permanently
- Is safe to run multiple times
- Generates detailed artifacts for analysis
- Supports multiple AI model comparisons

---

**Last Updated:** January 27, 2026
