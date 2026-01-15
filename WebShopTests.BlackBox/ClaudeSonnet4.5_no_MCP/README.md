# Webshop Black Box Tests - Claude Sonnet 4.5 (No MCP)

## Overview
This test suite provides comprehensive end-to-end testing for the webshop application using Playwright for .NET. The tests are designed to exploratively test the entire web UI without using MCP functionality.

## Technical Stack
- **Framework**: Playwright for .NET (v1.57.0)
- **Language**: C# (.NET 9.0)
- **Test Framework**: xUnit
- **Pattern**: Page Object Model (POM)

## Test Structure

### 📁 Page Objects (`PageObjects/`)
Page Object Models encapsulate page-specific functionality:
- `BasePage.cs` - Base class with common functionality
- `HomePageModel.cs` - Homepage interactions
- `ProductPageModel.cs` - Product listing and details
- `CartPageModel.cs` - Shopping cart operations
- `CheckoutPageModel.cs` - Checkout process

### 📁 Helpers (`Helpers/`)
Utility classes for common operations:
- `TestDataGenerator.cs` - Generate test data (emails, names, etc.)
- `ScreenshotHelper.cs` - Screenshot and trace management
- `ElementDiscoveryHelper.cs` - Automatic element discovery

### 📁 Tests (`Tests/`)
Test classes organized by functionality:
- `WebshopExploratoryTests.cs` - Explorative navigation tests
- `ProductCatalogTests.cs` - Product browsing and filtering
- `ShoppingCartTests.cs` - Cart functionality tests
- `CheckoutProcessTests.cs` - End-to-end checkout flow
- `FormValidationTests.cs` - Form input validation tests
- `AccessibilityTests.cs` - ARIA, keyboard navigation, alt texts
- `ResponsiveTests.cs` - Multi-viewport testing
- `NegativeTests.cs` - Error handling and edge cases

## Test Categories
All tests are tagged with: `[Trait("Model", TestCategories.ClaudeSonnet45)]`

This allows filtering tests by LLM model:
```bash
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Category
```bash
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Run Specific Test Class
```bash
dotnet test --filter "FullyQualifiedName~WebshopExploratoryTests"
```

### Run with Screenshots on Failure
Screenshots and traces are automatically captured on test failure and saved to:
- `test-results/screenshots/`
- `test-results/traces/`

## Test Coverage

### ✅ Functional Testing
- Homepage navigation and element discovery
- Product browsing and search
- Shopping cart operations (add, update, remove)
- Checkout process (guest and registered)
- Form submissions with validation

### ✅ Accessibility Testing
- ARIA labels verification
- Alt text presence on images
- Keyboard navigation (Tab, Enter, Escape)
- Focus management
- Screen reader compatibility markers

### ✅ Responsive Testing
- Desktop (1920x1080)
- Tablet (768x1024)
- Mobile (375x667)
- Mobile landscape (667x375)

### ✅ Validation Testing
- Required field validation
- Email format validation
- Phone number validation
- Credit card format validation
- Quantity limits

### ✅ Negative Testing
- Invalid form submissions
- Out-of-stock scenarios
- Payment failures
- Network error handling
- Session timeout handling

## Best Practices Implemented

1. **Page Object Pattern**: Separates test logic from page structure
2. **Async/Await**: All operations use proper async patterns
3. **Explicit Waits**: Uses Playwright's auto-waiting with explicit overrides when needed
4. **Meaningful Assertions**: Clear error messages for failures
5. **Screenshot on Failure**: Automatic debugging artifacts
6. **Test Isolation**: Each test is independent and can run in parallel
7. **Data-Driven Tests**: Using Theory with InlineData for parameterized tests

## Configuration

### Base URL
Default: `http://localhost:5253/webshop.html`

Can be overridden via environment variable:
```bash
$env:WEBSHOP_BASE_URL="http://your-url.com"
dotnet test
```

### Timeouts
- Default timeout: 30 seconds
- Navigation timeout: 30 seconds
- Expect timeout: 5 seconds

## Continuous Integration

The tests are CI-ready and can be integrated with:
- GitHub Actions
- Azure DevOps
- Jenkins
- GitLab CI

Example GitHub Actions workflow included in `ci-example.yml`

## Troubleshooting

### Playwright Browsers Not Installed
```bash
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

### Tests Timing Out
- Check if the webshop is running on http://localhost:5253
- Increase timeout values in `BasePage.cs`

### Screenshots Not Generated
- Ensure `test-results` directory has write permissions
- Check that `ScreenshotHelper` is properly initialized

## Generated Test Data
Tests use realistic fake data:
- Names: John Doe, Jane Smith, etc.
- Emails: test_{timestamp}@example.com
- Addresses: Valid US addresses
- Phone: Valid format (555-0100 to 555-0199)
- Credit Cards: Test card numbers (4111111111111111)

## Maintenance

### Adding New Tests
1. Create test class in `Tests/` directory
2. Inherit from `IAsyncLifetime` for setup/teardown
3. Add `[Trait("Model", TestCategories.ClaudeSonnet45)]`
4. Use Page Objects for interactions
5. Include meaningful assertions

### Adding New Pages
1. Create Page Object Model in `PageObjects/`
2. Inherit from `BasePage`
3. Define locators as properties
4. Create methods for user actions
5. Add navigation helpers

## Contact & Support
For issues or questions about these tests, please refer to the project documentation or contact the development team.

---
**Generated**: January 2026
**Test Category**: Claude Sonnet 4.5 (No MCP)
**Version**: 1.0.0
