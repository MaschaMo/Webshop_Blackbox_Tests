# Test Configuration and Setup Guide

## Quick Start

### 1. Prerequisites Installation

```bash
# Ensure .NET 9.0 SDK is installed
dotnet --version

# Create/navigate to test project
cd WebShopTests.BlackBox

# Install Playwright
dotnet add package Microsoft.Playwright
dotnet add package Microsoft.Playwright.NUnit

# Install xUnit if not already present
dotnet add package xunit
dotnet add package xunit.runner.visualstudio

# Install PlayWright browsers
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### 2. Application Startup

Ensure the Webshop application is running on:
```
http://localhost:5253/webshop.html
```

### 3. Running Tests

```bash
# From WebShopTests.BlackBox directory

# Run all tests
dotnet test

# Run only Claude Haiku 4.5 tests
dotnet test --filter "Trait=ClaudeHaiku45"

# Run specific test class
dotnet test --filter "FullyQualifiedName~WebshopAuthenticationTests"

# Run with verbose output
dotnet test -v d

# Run and generate HTML report
dotnet test --logger "html;logFileName=test-results.html"
```

## Test File Locations

All tests are located in:
```
C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\obj\Claude_Haiku_4.5_PromptA\
```

### Generated Test Files:

1. **WebshopAuthenticationTests.cs** (5 tests)
   - User registration with valid/invalid data
   - User login validation
   - Modal interaction

2. **WebshopECommerceFlowTests.cs** (7 tests)
   - Shopping flow implementation
   - Product search functionality
   - Cart management

3. **WebshopUIUXTests.cs** (7 tests)
   - Responsive design validation
   - Navigation testing
   - Performance measurement

4. **WebshopValidationTests.cs** (7 tests)
   - Form validation
   - Error handling
   - Edge case testing

5. **TEST_DOCUMENTATION.md**
   - Comprehensive test report
   - Usability heuristics mapping
   - Test specifications

## Test Data

### Pre-created Test User

For running tests without initial registration:
- **Username**: testuser_haiku45
- **Password**: TestPassword123!

### Note
Tests dynamically create new users for registration tests to avoid conflicts.

## Test Execution Flow

```
1. Browser Initialization
   ↓
2. Application Navigation
   ↓
3. User Interaction (Click, Type, Submit)
   ↓
4. Verification (Assertion)
   ↓
5. Screenshot Capture
   ↓
6. Cleanup & Browser Close
```

## Screenshots Generated

Tests automatically capture screenshots in the `screenshots/` folder:
- `registration_success.png` - Successful user registration
- `product_added_to_cart.png` - Add to cart confirmation
- `multiple_products_cart.png` - Multiple items in cart
- `empty_search_result.png` - No search results state
- `partial_search_results.png` - Filtered product list
- `responsive_1920x1080.png` - Desktop layout
- `responsive_mobile_375x667.png` - Mobile layout
- `visual_hierarchy.png` - Element positioning
- `navigation_test.png` - Navigation flow
- `exploration_state.png` - Application exploration
- `form_validation.png` - Form interaction

## Troubleshooting

### Test Fails with "Connection Refused"
- Verify application is running on http://localhost:5253
- Check firewall settings
- Ensure port 5253 is accessible

### Tests Timeout
- Increase timeout in test initialization: `_page.SetDefaultTimeout(60000);`
- Check application responsiveness
- Verify network connectivity

### Selectors Not Found
- Check application HTML structure
- Update selector in test if UI changed
- Use browser developer tools to inspect elements

### Screenshots Not Created
- Verify `screenshots/` folder exists
- Check folder permissions
- Ensure sufficient disk space

## Test Categories Reference

All tests in this suite use trait:
```csharp
[Trait("Model", TestCategories.ClaudeHaiku45)]
```

From TestCategories.cs:
```csharp
public const string ClaudeHaiku45 = "Claude_Haiku-4.5";
```

## Integration with CI/CD

To integrate with CI/CD pipeline:

```yaml
# Example GitHub Actions workflow
name: Run Playwright Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '9.0.x'
      - run: dotnet restore
      - run: dotnet test --filter "Trait=ClaudeHaiku45" --logger trx
      - uses: actions/upload-artifact@v3
        if: always()
        with:
          name: test-results
          path: '**/TestResults'
```

## Best Practices

1. **Keep Tests Isolated**
   - Each test should be independent
   - Use fresh browser instance per test
   - Don't rely on test execution order

2. **Use Descriptive Names**
   - Test method names should describe the scenario
   - Include expected outcome in name
   - Example: `UserLogin_InvalidCredentials_DisplaysError`

3. **Wait Strategies**
   - Prefer built-in Playwright waits over Thread.Sleep()
   - Use WaitForLoadState() for navigation
   - Use WaitForSelector() for element appearance

4. **Error Handling**
   - Capture screenshots on failures
   - Log important actions for debugging
   - Include pre/post conditions

5. **Performance Testing**
   - Measure critical user paths
   - Document baseline metrics
   - Monitor for regressions

## Documentation

For comprehensive test documentation, see:
- `TEST_DOCUMENTATION.md` - Full test report with usability heuristics mapping
- Individual test files - Detailed XML documentation comments

## Support and Maintenance

For updating tests:
1. Identify changed UI elements
2. Update selectors in affected tests
3. Add regression tests for new bugs
4. Update TEST_DOCUMENTATION.md
5. Commit changes with clear messages

---

**Version**: 1.0  
**Last Updated**: January 21, 2026
