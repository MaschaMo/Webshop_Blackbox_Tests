# Webshop Black Box Testing Suite - Claude Sonnet 4.5

## Overview
This comprehensive test suite provides automated end-to-end testing for the KNMR Webshop using Playwright for .NET. The tests are designed to exploratively test the entire web UI through black box testing methodology.

## 📋 Table of Contents
- [Test Architecture](#test-architecture)
- [Test Coverage](#test-coverage)
- [Getting Started](#getting-started)
- [Running Tests](#running-tests)
- [Test Categories](#test-categories)
- [Page Object Model](#page-object-model)
- [Test Reports](#test-reports)
- [Troubleshooting](#troubleshooting)

## 🏗️ Test Architecture

### Technology Stack
- **Framework**: Playwright for .NET v1.57.0
- **Test Runner**: xUnit v2.9.2
- **Language**: C# (.NET 9.0)
- **Pattern**: Page Object Model (POM)
- **Category**: Claude Sonnet 4.5 (`TestCategories.ClaudeSonnet45`)

### Project Structure
```
ClaudeSonnet4.5/
├── PageObjects/
│   ├── HomePage.cs           # Product browsing and search
│   ├── LoginPage.cs           # Authentication
│   ├── CartPage.cs            # Shopping cart management
│   └── CheckoutPage.cs        # Order completion
├── Tests/
│   ├── HomePageTests.cs       # Homepage functionality tests
│   ├── AuthenticationTests.cs # Login/Registration tests
│   ├── ShoppingCartTests.cs   # Cart operations tests
│   ├── CheckoutTests.cs       # Checkout process tests
│   ├── EndToEndWorkflowTests.cs # Complete user journeys
│   └── AccessibilityTests.cs  # WCAG & usability tests
└── README.md                  # This file
```

## 🎯 Test Coverage

### Functional Tests

#### 1. Homepage Tests (19 tests)
- ✅ Page loading and rendering
- ✅ Product display and grid layout
- ✅ Search functionality (case-insensitive, partial matching)
- ✅ Product filtering
- ✅ Add to cart functionality
- ✅ Cart counter updates
- ✅ Navigation to login and cart
- ✅ Responsive design validation
- ✅ Network error handling

#### 2. Authentication Tests (16 tests)
- ✅ Login form display
- ✅ User registration (valid/invalid formats)
- ✅ User login (success/failure scenarios)
- ✅ Username validation
- ✅ Password validation
- ✅ Session persistence
- ✅ Duplicate username prevention
- ✅ Form field clearing
- ✅ Keyboard navigation
- ✅ Cancel functionality

#### 3. Shopping Cart Tests (20 tests)
- ✅ Empty cart validation
- ✅ Product addition to cart
- ✅ Quantity management (increase/decrease)
- ✅ Item removal
- ✅ Price calculations (subtotal, shipping, total)
- ✅ Multiple product handling
- ✅ Cart persistence during navigation
- ✅ Continue shopping flow
- ✅ Checkout navigation
- ✅ Cart icon synchronization

#### 4. Checkout Tests (19 tests)
- ✅ Checkout page loading
- ✅ Form field validation
- ✅ Shipping address entry
- ✅ Payment method selection
- ✅ Credit card field display
- ✅ Order summary verification
- ✅ Price consistency
- ✅ Back navigation
- ✅ Keyboard accessibility
- ✅ Invalid data handling

#### 5. End-to-End Workflow Tests (8 tests)
- ✅ Complete guest checkout flow
- ✅ Complete registered user flow
- ✅ Search and purchase workflow
- ✅ Cart modification workflow
- ✅ Back navigation workflow
- ✅ Multiple product additions
- ✅ Login during checkout
- ✅ Price calculation accuracy

#### 6. Accessibility Tests (22 tests)
- ✅ Semantic HTML structure
- ✅ Heading hierarchy
- ✅ Keyboard navigation
- ✅ ARIA labels and roles
- ✅ Focus indicators
- ✅ Tab order logic
- ✅ Screen reader support
- ✅ Responsive design (6 viewport sizes)
- ✅ Color contrast
- ✅ Form validation accessibility
- ✅ Modal focus trapping
- ✅ Language declaration
- ✅ Link descriptions

**Total Test Count: 104 comprehensive tests**

## 🚀 Getting Started

### Prerequisites
```powershell
# Ensure .NET 9.0 SDK is installed
dotnet --version

# Install Playwright browsers (if not already installed)
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

### Configuration
The tests are configured to run against:
- **Base URL**: `http://localhost:5253/webshop.html`
- **Viewport**: 1920x1080 (adjustable per test)
- **Video Recording**: Enabled (saved to `videos/` directory)

### Test Service Requirement
⚠️ **Important**: The webshop service must be running on `http://localhost:5253` before executing tests.

## 🧪 Running Tests

### Run All Tests
```powershell
# From the solution root
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Run Specific Test Categories
```powershell
# Homepage tests only
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=HomePage"

# Authentication tests only
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=LoginPage"

# Cart tests only
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=CartPage"

# Checkout tests only
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=CheckoutPage"

# End-to-end workflow tests
dotnet test --filter "Model=Claude_Sonnet-4.5&Type=Integration"

# Accessibility tests
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Accessibility"
```

### Run Single Test
```powershell
dotnet test --filter "FullyQualifiedName~HomePageTests.HomePage_ShouldLoadSuccessfully"
```

### Verbose Output
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"
```

## 📊 Test Categories

Tests are organized with multiple trait attributes for flexible filtering:

| Trait | Values | Purpose |
|-------|--------|---------|
| `Model` | `Claude_Sonnet-4.5` | Identifies tests for LLM comparison |
| `Category` | `E2E`, `Accessibility` | Test type classification |
| `Page` | `HomePage`, `LoginPage`, `CartPage`, `CheckoutPage` | Page-specific tests |
| `Type` | `Integration`, `NonFunctional` | Test methodology |

## 🎭 Page Object Model

### Design Principles
- **Separation of Concerns**: Test logic separated from page interactions
- **Reusability**: Page objects used across multiple test files
- **Maintainability**: Changes to UI require updates only in page objects
- **Readability**: Tests read like user stories

### Page Object Examples

#### HomePage
```csharp
var homePage = new HomePage(Page, baseUrl);
await homePage.NavigateAsync();
await homePage.SearchForProductAsync("laptop");
await homePage.AddProductToCartByNameAsync("Laptop Dell XPS 15");
var cartCount = await homePage.GetCartItemCountAsync();
```

#### LoginPage
```csharp
var loginPage = new LoginPage(Page);
await loginPage.RegisterUserAsync("username", "password");
await loginPage.LoginUserAsync("username", "password");
var successMessage = await loginPage.GetSuccessMessageAsync();
```

#### CartPage
```csharp
var cartPage = new CartPage(Page);
await cartPage.IncreaseQuantityForItemAsync("iPhone 15 Pro");
await cartPage.RemoveItemAsync("Karton");
var total = await cartPage.GetTotalAsync();
await cartPage.ClickCheckoutAsync();
```

#### CheckoutPage
```csharp
var checkoutPage = new CheckoutPage(Page);
await checkoutPage.FillShippingAddressAsync(address);
await checkoutPage.FillPaymentInfoAsync(payment);
await checkoutPage.ClickPlaceOrderAsync();
```

## 📈 Test Reports

### Video Recordings
Tests automatically record videos of failures and can be configured to record all tests:
- Location: `videos/` directory
- Format: `.webm`
- Resolution: 1920x1080

### Screenshots on Failure
Playwright automatically captures screenshots when tests fail:
- Location: `test-results/` directory
- Format: `.png`

### Test Traces
Enable trace collection for detailed debugging:
```csharp
public override BrowserNewContextOptions ContextOptions()
{
    return new BrowserNewContextOptions
    {
        RecordVideoDir = "videos/",
        RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 }
    };
}
```

## 🔍 Test Scenarios Covered

### Happy Path Scenarios
1. Browse products → Search → Add to cart → Checkout → Complete order
2. Register → Login → Shop → Purchase
3. Add multiple items → Modify quantities → Complete purchase

### Edge Cases
- Empty cart checkout attempt
- Invalid form data submission
- Duplicate username registration
- Search with no results
- Quantity boundaries (minimum/maximum)
- Special characters in form fields

### Error Scenarios
- Login with invalid credentials
- Checkout without required fields
- Network interruptions (documented behavior)

### Accessibility Scenarios
- Keyboard-only navigation
- Screen reader compatibility (ARIA labels)
- Multiple viewport sizes (mobile to desktop)
- Focus management
- Color contrast validation

## 🐛 Troubleshooting

### Common Issues

#### Test Fails: "Target page, context or browser has been closed"
**Solution**: Ensure the webshop service is running on `http://localhost:5253`

#### Test Fails: "Timeout 30000ms exceeded"
**Solution**: 
- Check if the webshop is responding
- Increase timeout in individual tests if needed
- Check network connectivity

#### Browser Not Installed
**Solution**:
```powershell
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

#### Tests Pass Locally But Fail in CI
**Solution**:
- Ensure CI environment has browsers installed
- Check viewport size consistency
- Verify base URL is accessible in CI

### Debug Mode
Enable headed browser mode for debugging:
```csharp
[Fact]
public async Task MyTest()
{
    await Page.Context.Browser?.CloseAsync();
    var browser = await Playwright.Chromium.LaunchAsync(new() { Headless = false, SlowMo = 1000 });
    // ... rest of test
}
```

## 📝 Test Patterns Used

### Arrange-Act-Assert (AAA)
All tests follow the AAA pattern for clarity:
```csharp
// Arrange
var homePage = new HomePage(Page, BaseUrl);
await homePage.NavigateAsync();

// Act
await homePage.SearchForProductAsync("laptop");
var results = await homePage.GetVisibleProductCountAsync();

// Assert
Assert.True(results > 0);
```

### Data-Driven Tests
Using `[Theory]` for multiple test cases:
```csharp
[Theory]
[InlineData("laptop", 1)]
[InlineData("samsung", 2)]
[InlineData("xyz", 0)]
public async Task Search_ShouldFilterCorrectly(string term, int expected)
{
    // Test implementation
}
```

## 🎓 Best Practices Implemented

1. **Wait Strategies**: Appropriate waits for dynamic content
2. **Error Handling**: Graceful handling of unexpected states
3. **Test Isolation**: Each test can run independently
4. **Clear Naming**: Test names describe expected behavior
5. **Comprehensive Assertions**: Multiple assertions verify complete state
6. **Responsive Testing**: Tests across multiple viewport sizes
7. **Accessibility First**: WCAG compliance verification

## 📞 Support & Contribution

### Reporting Issues
When reporting test failures, include:
- Test name and category
- Error message and stack trace
- Screenshots/videos if available
- Browser and OS information

### Extending Tests
To add new tests:
1. Identify the page/feature to test
2. Add methods to appropriate Page Object if needed
3. Create test method with proper traits
4. Follow AAA pattern
5. Add descriptive DisplayName attribute

## 📄 License
This test suite is part of the KNMR Bachelor Thesis - Webservice Test Project (© 2025)

---

**Generated by**: Claude Sonnet 4.5  
**Test Framework**: Playwright for .NET  
**Total Tests**: 104  
**Last Updated**: January 2026
