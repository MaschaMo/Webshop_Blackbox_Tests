# WebShop Black Box E2E Tests - Claude Sonnet 4.5

## Overview

Comprehensive Black Box End-to-End tests for the WebShop application using Playwright for .NET. These tests use **explorative analysis** to automatically discover and test the entire web UI without relying on specific implementation details.

**Model:** Claude Sonnet 4.5  
**Test Category:** `Claude_Sonnet-4.5`  
**Start URL:** http://localhost:5253/webshop.html

## Features

### 🔍 Explorative Testing
- **Automatic Element Discovery**: Identifies all interactive elements (buttons, links, forms) dynamically
- **Smart Navigation**: Explores the application structure and discovers all accessible pages
- **Adaptive Selectors**: Uses multiple selector strategies to find elements reliably

### ✅ Comprehensive Test Coverage
- **Interactive Elements Testing**: Tests all clickable elements
- **Form Validation**: Tests forms with valid and invalid data
- **Positive & Negative Scenarios**: Covers both success and failure paths
- **Accessibility Checks**: ARIA labels, alt texts, keyboard navigation
- **Responsive Design**: Tests across multiple viewports
- **Performance Metrics**: Measures page load times
- **E-commerce Flows**: Complete purchase journey testing

### 🎯 Test Categories

1. **HomePage Load Test** - Verifies homepage loads successfully
2. **Explorative Navigation** - Discovers and tests all clickable elements
3. **Form Testing** - Tests form inputs with valid/invalid data
4. **Accessibility** - Checks ARIA labels, alt text, keyboard navigation
5. **Responsive Design** - Tests multiple viewport sizes
6. **E-commerce Flow** - End-to-end purchase journey
7. **Keyboard Navigation** - Tests tab navigation and focus management
8. **Negative Testing** - Invalid scenarios and edge cases
9. **Performance Testing** - Page load time measurements
10. **Site Discovery** - Maps all pages in the application

## Technical Stack

- **Framework**: Playwright for .NET v1.57.0
- **Test Framework**: XUnit v2.9.2
- **Assertions**: FluentAssertions v8.8.0
- **Language**: C# (.NET 9.0)
- **Pattern**: Page Object Model (POM)

## Project Structure

```
Claude_Sonnet-4.5_PromptC/
├── Configuration/
│   ├── TestConfiguration.cs      # Test configuration constants
│   └── TestDataGenerator.cs      # Test data generation utilities
├── Helpers/
│   └── ExplorationHelper.cs      # Explorative testing utilities
├── PageObjects/
│   ├── BasePage.cs               # Base page object with common functionality
│   └── WebShopPage.cs            # WebShop-specific page object
├── Tests/
│   └── WebShopExplorativeTests.cs # Main test suite
├── appsettings.json              # Application settings
├── AssemblyInfo.cs               # XUnit configuration
└── README.md                     # This file
```

## Prerequisites

1. **.NET 9.0 SDK** installed
2. **WebShop application** running on http://localhost:5253
3. **Playwright browsers** installed (will be installed automatically on first run)

## Installation

### 1. Install Playwright Browsers

```powershell
# From the project root directory
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox
dotnet build

# Install Playwright browsers
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### 2. Verify Installation

```powershell
# Check if browsers are installed
pwsh bin/Debug/net9.0/playwright.ps1 install --help
```

## Running Tests

### Run All Tests

```powershell
# Run all Claude Sonnet 4.5 tests
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Run Specific Test

```powershell
# Run a specific test
dotnet test --filter "FullyQualifiedName~WebShopExplorativeTests.HomePage_Should_Load_Successfully"

# Run explorative navigation test
dotnet test --filter "FullyQualifiedName~Explore_All_Clickables_Navigate_Application"

# Run accessibility tests
dotnet test --filter "FullyQualifiedName~Accessibility_Checks_ARIA_Labels_Alt_Text"

# Run e-commerce flow test
dotnet test --filter "FullyQualifiedName~Typical_Ecommerce_Flow_AddToCart_And_Checkout"
```

### Run with Different Options

```powershell
# Run with verbose output
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"

# Run specific test categories
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Smoke"

# Run and generate HTML report
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "html;logfilename=testresults.html"
```

### Run Tests in Headed Mode (Show Browser)

By default, tests run in headless mode. To see the browser:

1. Modify `appsettings.json`:
```json
{
  "Playwright": {
    "Headless": false,
    "SlowMo": 100
  }
}
```

Or set environment variable:
```powershell
$env:HEADED="1"
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## Test Results

### Output Directories

All test results are saved in:
```
WebShopTests.BlackBox/bin/Debug/net9.0/test-results/
├── screenshots/         # Screenshots (taken on each test)
├── videos/             # Video recordings of test runs
├── traces/             # Playwright traces for debugging
├── html/               # HTML failure reports
└── reports/            # Test execution reports
```

### Viewing Results

#### Screenshots
Located in `test-results/screenshots/` with timestamps and test names.

#### Videos
Located in `test-results/videos/` - one video per test.

#### Playwright Traces
To view traces:
```powershell
# Install Playwright CLI
dotnet tool install --global Microsoft.Playwright.CLI

# View trace
playwright show-trace test-results/traces/trace.zip
```

#### HTML Reports
Open HTML files in `test-results/html/` in a browser.

## Test Categories

### 1. HomePage Load Test
**Purpose**: Verify the homepage loads correctly  
**Validation**: Title, URL, page content

### 2. Explorative Navigation
**Purpose**: Discover and test all interactive elements  
**Coverage**:
- Buttons, links, form controls
- Navigation paths
- Dynamic content

### 3. Form Testing
**Purpose**: Test form inputs with various data types  
**Test Cases**:
- Valid data (email, phone, text)
- Invalid data (malformed, XSS attempts, SQL injection)
- Required field validation
- Pattern matching

### 4. Accessibility Testing
**Purpose**: Ensure application is accessible  
**Checks**:
- Images have alt text
- Buttons have labels or aria-labels
- Form inputs have associated labels
- Links have descriptive text
- Proper ARIA attributes

### 5. Responsive Design
**Purpose**: Test across different viewports  
**Viewports Tested**:
- 1920x1080 (Desktop Full HD)
- 1366x768 (Desktop HD)
- 768x1024 (Tablet Portrait)
- 375x667 (Mobile iPhone)
- 414x896 (Mobile iPhone Plus)

### 6. E-commerce Flow
**Purpose**: Test complete purchase journey  
**Steps**:
1. Load products
2. Add to cart
3. View cart
4. Proceed to checkout
5. Fill checkout form
6. Complete purchase

### 7. Keyboard Navigation
**Purpose**: Test keyboard accessibility  
**Tests**:
- Tab navigation through elements
- Focus management
- Enter key activation
- Escape key handling

### 8. Negative Testing
**Purpose**: Test error handling  
**Scenarios**:
- Empty cart checkout
- Invalid form submissions
- XSS/SQL injection attempts
- Non-existent pages
- Network errors

### 9. Performance Testing
**Purpose**: Measure application performance  
**Metrics**:
- Page load time
- Time to interactive
- Resource loading time

### 10. Site Discovery
**Purpose**: Map application structure  
**Output**: List of all discovered pages

## Configuration

### Test Configuration
Edit `Configuration/TestConfiguration.cs` to modify:
- Base URL
- Timeouts
- Viewport sizes
- Directory paths

### Playwright Configuration
Edit `appsettings.json` to modify:
- Browser type (chromium/firefox/webkit)
- Headless mode
- Slow motion (for debugging)
- Screenshot/video settings

## Debugging

### Enable Headed Mode
```powershell
# Edit appsettings.json
"Headless": false,
"SlowMo": 100
```

### View Playwright Inspector
```powershell
$env:PWDEBUG="1"
dotnet test --filter "FullyQualifiedName~YourTestName"
```

### Enable Verbose Logging
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"
```

## Best Practices

### 1. Page Object Pattern
- All page interactions go through page objects
- Tests should not contain raw selectors
- Page objects encapsulate page structure

### 2. Explorative Approach
- Tests discover elements dynamically
- Multiple selector strategies for resilience
- Graceful fallbacks for missing elements

### 3. Assertions
- Use FluentAssertions for readable assertions
- Include descriptive messages in assertions
- Assert on user-visible behavior

### 4. Test Data
- Use `TestDataGenerator` for consistent test data
- Include boundary values
- Test with malicious input (XSS, SQL injection)

### 5. Screenshots & Videos
- Captured automatically on all tests
- Useful for debugging failures
- Review after test runs

## Troubleshooting

### Tests Fail with "Browser not found"
```powershell
# Reinstall Playwright browsers
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Tests Timeout
- Increase timeout in `TestConfiguration.cs`
- Check if application is running on correct port
- Verify network connectivity

### Elements Not Found
- Tests use explorative approach with fallbacks
- Check if application structure has changed
- Review screenshots to see page state

### Permission Errors
```powershell
# Run as administrator or check folder permissions
icacls test-results /grant Everyone:F /T
```

## Continuous Integration

### GitHub Actions Example

```yaml
name: E2E Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '9.0.x'
      - name: Install dependencies
        run: dotnet restore
      - name: Build
        run: dotnet build --no-restore
      - name: Install Playwright
        run: pwsh bin/Debug/net9.0/playwright.ps1 install
      - name: Run tests
        run: dotnet test --filter "Model=Claude_Sonnet-4.5" --no-build --verbosity normal
      - name: Upload test results
        uses: actions/upload-artifact@v3
        if: always()
        with:
          name: test-results
          path: bin/Debug/net9.0/test-results/
```

## Contributing

When adding new tests:
1. Follow the Page Object Pattern
2. Use the explorative approach when possible
3. Add appropriate test categories
4. Include descriptive test names
5. Add comments for complex logic
6. Ensure tests are independent and can run in any order

## License

This test suite is part of the WebShop project.

## Support

For issues or questions:
1. Check the troubleshooting section
2. Review test output and screenshots
3. Check Playwright documentation: https://playwright.dev/dotnet/

---

**Last Updated**: January 26, 2026  
**Test Category**: Claude_Sonnet-4.5  
**Version**: 1.0.0
