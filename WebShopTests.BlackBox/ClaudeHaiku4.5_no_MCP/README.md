# Webshop Black Box Tests - Claude Haiku 4.5

## Overview

This test suite provides comprehensive Black Box end-to-end tests for the webshop application using Playwright for .NET. The tests are specifically designed for **Claude Haiku 4.5** model evaluation and do **NOT use any MCP (Model Context Protocol)** functionality.

## Test Stack

- **Framework**: Playwright for .NET (v1.57.0)
- **Language**: C# / .NET 9.0
- **Test Runner**: xUnit
- **Pattern**: Page Object Model (POM)
- **Target URL**: http://localhost:5253/webshop.html

## Test Categories

All tests are tagged with:
- **Model**: `Claude_Haiku-4.5` (from TestCategories)
- **Category**: Specific test type (Exploratory, FormValidation, Accessibility, Responsive, ShoppingCart)

## Project Structure

```
ClaudeHaiku4.5_no_MCP/
├── PageObjects/          # Page Object Models
│   ├── BasePage.cs           - Base class with common functionality
│   ├── HomePageModel.cs      - Homepage interactions and element discovery
│   ├── CartPageModel.cs      - Shopping cart operations
│   └── CheckoutPageModel.cs  - Checkout form and validation
├── Helpers/              # Helper utilities
│   ├── ScreenshotHelper.cs   - Screenshot and trace management
│   └── TestDataGenerator.cs  - Test data generation
├── Tests/                # Test classes
│   ├── WebshopExploratoryTests.cs  - Exploratory testing
│   ├── FormValidationTests.cs      - Form validation (positive/negative)
│   ├── AccessibilityTests.cs       - ARIA, alt text, keyboard navigation
│   ├── ResponsiveTests.cs          - Responsive design testing
│   └── ShoppingCartTests.cs        - Shopping cart functionality
└── Documentation/        # Documentation files
    ├── README.md               - This file
    ├── QUICK_REFERENCE.md      - Quick command reference
    └── TEST_EXECUTION_GUIDE.md - Detailed execution guide
```

## Test Coverage

### 1. Exploratory Tests (WebshopExploratoryTests.cs)
- ✅ Homepage loading and verification
- ✅ Automatic discovery of interactive elements (links, buttons, inputs)
- ✅ Navigation through all accessible links
- ✅ Product discovery and listing
- ✅ Add to cart functionality
- ✅ Complete shopping flow end-to-end
- ✅ Search functionality
- ✅ Image loading verification
- ✅ Browser navigation (back/forward)
- ✅ Page load performance

**Total Tests**: 10

### 2. Form Validation Tests (FormValidationTests.cs)
- ✅ Valid form submission
- ✅ Empty form validation
- ✅ Invalid email validation
- ✅ Boundary value testing
- ✅ XSS prevention testing
- ✅ SQL injection prevention
- ✅ Character limit testing
- ✅ Multiple customer submissions
- ✅ Form reset and resubmit
- ✅ Form field accessibility

**Total Tests**: 10

### 3. Accessibility Tests (AccessibilityTests.cs)
- ✅ Image alt text verification
- ✅ Form label associations
- ✅ Keyboard navigation testing
- ✅ ARIA roles verification
- ✅ Color contrast checking
- ✅ Heading structure verification
- ✅ Page language detection
- ✅ Button accessible names
- ✅ Comprehensive accessibility check
- ✅ Keyboard-only shopping flow

**Total Tests**: 10

### 4. Responsive Tests (ResponsiveTests.cs)
- ✅ Desktop view (1920x1080)
- ✅ Tablet view (768x1024)
- ✅ Mobile iPhone (375x667)
- ✅ Mobile Android (414x896)
- ✅ Responsive navigation menu
- ✅ Mobile add-to-cart flow
- ✅ Text readability on mobile
- ✅ Touch target sizes
- ✅ Landscape orientation
- ✅ Element visibility comparison

**Total Tests**: 10

### 5. Shopping Cart Tests (ShoppingCartTests.cs)
- ✅ Add single product
- ✅ Add multiple products
- ✅ Remove items from cart
- ✅ Update item quantity
- ✅ Cart total calculation
- ✅ Empty cart message
- ✅ Continue shopping
- ✅ Proceed to checkout
- ✅ Cart persistence across navigation
- ✅ Invalid quantity handling

**Total Tests**: 10

**TOTAL TEST SUITE**: 50 Tests

## Key Features

### Automatic Element Discovery
Tests automatically identify and test:
- All clickable elements (buttons, links)
- All form inputs
- Interactive components
- Products and their properties

### Page Object Pattern
Clean separation of concerns:
- Page objects encapsulate page-specific logic
- Tests focus on business scenarios
- Reusable components across tests

### Comprehensive Assertions
- Meaningful error messages
- Detailed console output
- Screenshots on each test step
- Trace files for debugging

### Test Data Generation
- Valid customer data
- Invalid data for negative tests
- Boundary values
- XSS and SQL injection test strings

## Prerequisites

1. .NET 9.0 SDK installed
2. Playwright browsers installed
3. Webshop application running on http://localhost:5253/webshop.html

## Installation

```powershell
# Navigate to project directory
cd C:\Users\MMosel\Webshop_Blackbox_Tests

# Restore packages
dotnet restore

# Install Playwright browsers
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

## Running Tests

### Run All Claude Haiku 4.5 Tests
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5"
```

### Run Specific Test Categories
```powershell
# Exploratory tests only
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Exploratory"

# Form validation tests only
dotnet test --filter "Model=Claude_Haiku-4.5&Category=FormValidation"

# Accessibility tests only
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Accessibility"

# Responsive tests only
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Responsive"

# Shopping cart tests only
dotnet test --filter "Model=Claude_Haiku-4.5&Category=ShoppingCart"
```

### Run Specific Test
```powershell
dotnet test --filter "FullyQualifiedName~WebshopExploratoryTests.Test01_HomePage_Should_Load_Successfully"
```

### Run with Detailed Output
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5" --logger "console;verbosity=detailed"
```

## Test Artifacts

All test runs generate artifacts in the `test-results` directory:

```
test-results/
├── screenshots/          # Step-by-step screenshots
│   └── [TestName]/
│       ├── 01_step_name.png
│       ├── 02_step_name.png
│       └── failure_reason.png
├── traces/               # Playwright traces
│   └── [TestName]/
│       └── trace_timestamp.zip
├── videos/               # Video recordings
│   └── video.webm
└── reports/              # HTML reports
    └── test_report.html
```

### Viewing Traces
```powershell
# View trace in Playwright trace viewer
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 show-trace test-results/traces/[TestName]/trace_timestamp.zip
```

## Configuration

Tests are configured for:
- **Headless mode**: Yes (browser runs without UI)
- **Browser**: Chromium
- **Default viewport**: 1920x1080 (varies for responsive tests)
- **Video recording**: Enabled
- **Screenshot**: On each test step
- **Tracing**: Enabled with screenshots and snapshots

## Test Design Principles

### 1. Black Box Testing
- Tests interact with the application as a user would
- No access to internal implementation
- Focus on observable behavior

### 2. Exploratory Approach
- Automatic discovery of UI elements
- Dynamic navigation through the application
- Adaptive to different page structures

### 3. Positive and Negative Testing
- Valid data scenarios (happy path)
- Invalid data scenarios (error handling)
- Boundary values and edge cases

### 4. Accessibility First
- ARIA labels and roles
- Keyboard navigation
- Screen reader compatibility
- Color contrast

### 5. Cross-Device Testing
- Desktop, tablet, and mobile viewports
- Responsive design verification
- Touch target sizes

## Troubleshooting

### Browsers Not Installed
```powershell
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

### Application Not Running
Ensure the webshop is running at http://localhost:5253/webshop.html before running tests.

### Port Conflicts
If the default port is unavailable, update the `BaseUrl` in `BasePage.cs`.

### Test Timeouts
Increase timeout values in individual tests if needed:
```csharp
await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
{ 
    Timeout = 60000 // Increase to 60 seconds
});
```

## Best Practices

1. **Run tests against stable environment**: Ensure application is running and stable
2. **Review test artifacts**: Check screenshots and traces for failures
3. **Run categories separately**: For focused testing and faster feedback
4. **Monitor console output**: Tests provide detailed logging
5. **Keep browser drivers updated**: Run `playwright install` regularly

## Test Execution Time

Approximate execution times:
- Exploratory Tests: ~2-3 minutes
- Form Validation Tests: ~2-3 minutes
- Accessibility Tests: ~2-3 minutes
- Responsive Tests: ~3-4 minutes
- Shopping Cart Tests: ~2-3 minutes

**Total Suite**: ~12-16 minutes

## CI/CD Integration

### GitHub Actions Example
```yaml
- name: Run Claude Haiku 4.5 Tests
  run: dotnet test --filter "Model=Claude_Haiku-4.5" --logger "trx;LogFileName=test-results.trx"
  
- name: Upload Test Results
  uses: actions/upload-artifact@v3
  with:
    name: test-results
    path: test-results/
```

## Maintenance

### Adding New Tests
1. Create test method in appropriate test class
2. Add `[Trait("Model", TestCategories.ClaudeHaiku45)]` attribute
3. Add category trait if needed
4. Follow existing naming conventions
5. Add screenshot captures at key steps

### Updating Page Objects
1. Modify page object in `PageObjects/` directory
2. Update selectors if UI changes
3. Add new methods for new functionality
4. Maintain backward compatibility

## Support

For issues or questions:
1. Check test artifacts (screenshots, traces)
2. Review console output for detailed error messages
3. Verify application is running correctly
4. Check Playwright documentation: https://playwright.dev/dotnet/

## License

This test suite is part of the Webshop Black Box Testing project.

---

**Version**: 1.0  
**Date**: January 2026  
**Model**: Claude Haiku 4.5  
**Framework**: Playwright for .NET 1.57.0
