# Quick Reference - Claude Haiku 4.5 Tests

## Essential Commands

### Run All Tests
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5"
```

### Run by Category
```powershell
# Exploratory
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Exploratory"

# Form Validation
dotnet test --filter "Model=Claude_Haiku-4.5&Category=FormValidation"

# Accessibility
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Accessibility"

# Responsive
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Responsive"

# Shopping Cart
dotnet test --filter "Model=Claude_Haiku-4.5&Category=ShoppingCart"
```

### Run with Detailed Logging
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5" --logger "console;verbosity=detailed"
```

### View Test Results
```powershell
# View trace file
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 show-trace test-results/traces/[TestName]/trace_timestamp.zip
```

## Test Counts

| Category | Tests | Description |
|----------|-------|-------------|
| Exploratory | 10 | Element discovery, navigation, end-to-end flows |
| FormValidation | 10 | Valid/invalid data, XSS, SQL injection |
| Accessibility | 10 | ARIA, keyboard nav, alt text |
| Responsive | 10 | Desktop, tablet, mobile viewports |
| ShoppingCart | 10 | Add, remove, update cart operations |
| **TOTAL** | **50** | Complete test coverage |

## Project Structure

```
ClaudeHaiku4.5_no_MCP/
├── PageObjects/       # Page models (BasePage, HomePage, CartPage, CheckoutPage)
├── Helpers/           # ScreenshotHelper, TestDataGenerator
├── Tests/             # 5 test classes, 50 tests total
└── Documentation/     # README, guides
```

## Key Features

✅ **No MCP**: Pure Playwright without Model Context Protocol  
✅ **Page Object Pattern**: Clean, maintainable structure  
✅ **Auto-Discovery**: Finds all interactive elements  
✅ **50 Comprehensive Tests**: Full black box coverage  
✅ **Screenshots & Traces**: Full debugging support  
✅ **Valid & Invalid Data**: Positive and negative testing  
✅ **Accessibility**: ARIA, keyboard navigation, alt text  
✅ **Responsive**: Desktop, tablet, mobile testing  

## Test Results Location

```
test-results/
├── screenshots/      # PNG screenshots per test step
├── traces/          # Playwright trace files (.zip)
├── videos/          # WebM video recordings
└── reports/         # HTML test reports
```

## Common Tasks

### Install Playwright Browsers
```powershell
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

### Build Project
```powershell
dotnet build
```

### Restore Packages
```powershell
dotnet restore
```

### Run Single Test
```powershell
dotnet test --filter "FullyQualifiedName~Test01_HomePage_Should_Load_Successfully"
```

## Prerequisites Checklist

- [ ] .NET 9.0 SDK installed
- [ ] Playwright browsers installed
- [ ] Webshop running at http://localhost:5253/webshop.html
- [ ] NuGet packages restored

## Test Configuration

| Setting | Value |
|---------|-------|
| Browser | Chromium |
| Headless | Yes |
| Viewport | 1920x1080 (varies for responsive) |
| Timeout | 30000ms (30s) |
| Video | Enabled |
| Screenshots | Every step |
| Tracing | Enabled |

## Typical Execution Time

- Single test: ~10-20 seconds
- Category: ~2-4 minutes
- Full suite: ~12-16 minutes

## Test Categories Summary

### 1. Exploratory (10 tests)
- Homepage loading
- Element discovery (links, buttons, inputs)
- Navigation testing
- Product listing
- Shopping flow
- Search functionality
- Image verification
- Performance testing

### 2. Form Validation (10 tests)
- Valid form submission
- Required field validation
- Email validation
- Boundary values
- XSS prevention
- SQL injection prevention
- Character limits
- Multiple submissions

### 3. Accessibility (10 tests)
- Alt text verification
- Form label associations
- Keyboard navigation
- ARIA roles
- Color contrast
- Heading structure
- Accessible names
- Keyboard-only flow

### 4. Responsive (10 tests)
- Desktop (1920x1080)
- Tablet (768x1024)
- Mobile iPhone (375x667)
- Mobile Android (414x896)
- Responsive menu
- Touch targets
- Text readability
- Landscape mode

### 5. Shopping Cart (10 tests)
- Add products
- Remove items
- Update quantities
- Cart totals
- Empty cart
- Continue shopping
- Checkout flow
- Cart persistence
- Invalid quantities

## Quick Troubleshooting

| Issue | Solution |
|-------|----------|
| Browsers not installed | Run `playwright install` |
| App not running | Start webshop on port 5253 |
| Test timeouts | Increase timeout in code |
| Port conflicts | Update BaseUrl in BasePage.cs |

## Important Notes

🚫 **No MCP**: This test suite does NOT use Playwright MCP or any MCP functionality  
✅ **Claude Haiku 4.5**: Tests are tagged with correct model identifier  
📊 **50 Tests Total**: Comprehensive black box coverage  
🎯 **Black Box**: Tests interact as end-users, no internal access  

## Quick Start

```powershell
# 1. Navigate to project
cd C:\Users\MMosel\Webshop_Blackbox_Tests

# 2. Ensure app is running
# Start webshop on http://localhost:5253/webshop.html

# 3. Run tests
dotnet test --filter "Model=Claude_Haiku-4.5"

# 4. Check results
# Review test-results/ directory for artifacts
```

---

**Model**: Claude Haiku 4.5  
**Tests**: 50  
**Categories**: 5  
**Framework**: Playwright for .NET 1.57.0
