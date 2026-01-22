# KNMR Webshop - Automated Usability Test Suite

## Project Overview

This repository contains a comprehensive automated usability testing suite for the KNMR Webshop application, generated using **Claude Sonnet 4.5 AI** and the **Model Context Protocol (MCP)** for intelligent web application analysis.

### 🎯 Project Goals

1. **Validate Usability** - Ensure the webshop meets established usability heuristics
2. **Automate Testing** - Provide repeatable, consistent test coverage
3. **Document Behavior** - Capture actual application behavior with screenshots
4. **Measure Performance** - Track load times and response speeds
5. **AI-Powered Analysis** - Demonstrate MCP capabilities for test generation

---

## 📦 What's Included

### Test Files (5 files, 45 tests)

1. **WebshopAuthenticationTests.cs** (7 tests)
   - Login/registration flows
   - Credential validation
   - Duplicate username handling

2. **WebshopECommerceFlowTests.cs** (8 tests)
   - Product search functionality
   - Cart operations
   - Complete shopping journeys

3. **WebshopUIUXTests.cs** (11 tests)
   - Responsive design (desktop, tablet, mobile)
   - Visual consistency
   - Navigation patterns

4. **WebshopValidationTests.cs** (11 tests)
   - Form validation
   - Security testing (SQL injection, XSS)
   - Error handling

5. **WebshopPerformanceTests.cs** (8 tests)
   - Page load times
   - Search response time
   - Action feedback latency

### Documentation Files

- `00_START_HERE.md` - Navigation guide
- `README.md` - This file
- `SETUP_GUIDE.md` - Installation instructions
- `TEST_DOCUMENTATION.md` - Complete test specifications
- `TEST_CONFIGURATION.md` - Configuration details
- `SUMMARY.md` - Results and statistics
- `COMPLETION_REPORT.md` - Final project report

---

## 🚀 Quick Start

### Prerequisites

```powershell
# Verify .NET installation
dotnet --version  # Should be 9.0 or higher

# Verify Playwright browsers
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Run All Tests

```powershell
# Navigate to project
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox

# Run tests with filter
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Run by Category

```powershell
# High-priority tests only
dotnet test --filter "Model=Claude_Sonnet-4.5&Priority=High"

# Authentication tests
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Authentication"

# Performance tests
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Performance"
```

---

## 🧪 Test Categories

### By Usability Heuristic

| Heuristic | Description | Test Count |
|-----------|-------------|------------|
| **Effectiveness** | Can users complete tasks? | 15 tests |
| **Efficiency** | How quickly can tasks be done? | 12 tests |
| **Error Tolerance** | How well are errors handled? | 10 tests |
| **Consistency** | Is the UI predictable? | 5 tests |
| **Satisfaction** | Is the experience enjoyable? | 3 tests |

### By Priority

| Priority | Count | Focus |
|----------|-------|-------|
| **Critical** | 2 | Core functionality that must work |
| **High** | 18 | Important features for user satisfaction |
| **Medium** | 20 | Nice-to-have functionality |
| **Low** | 5 | Polish and refinements |

---

## 🏗️ Technical Architecture

### Test Framework Stack

```
xUnit (Test Runner)
  └── Playwright .NET (Browser Automation)
      └── Chromium (Browser Engine)
          └── KNMR Webshop (Application Under Test)
```

### Test Structure

```csharp
[Collection("Browser collection")]
public class WebshopTests : IAsyncLifetime
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;
    
    [Trait("Model", TestCategories.ClaudeSonnet45)]
    [Trait("Category", "ECommerce")]
    [Trait("Priority", "High")]
    [Fact]
    public async Task TestName_ExpectedBehavior_Condition()
    {
        // Arrange - Setup test preconditions
        // Act - Perform user actions
        // Assert - Verify expected outcomes
        // Screenshot - Capture visual evidence
    }
}
```

### Naming Convention

**Pattern**: `MethodName_ExpectedBehavior_Condition`

**Examples**:
- `LoginModal_OpensSuccessfully_WhenLoginButtonClicked`
- `Search_FiltersResultsInRealTime`
- `AddToCart_RequiresAuthentication_ForGuestUsers`

---

## 🎨 MCP-Powered Analysis

### How MCP Was Used

1. **Application Discovery**
   ```javascript
   // MCP browser tools analyzed the live application
   await page.goto('http://localhost:5253/webshop.html');
   await page.snapshot();  // Captured UI structure
   ```

2. **Interaction Testing**
   ```javascript
   // Real-time analysis of search functionality
   await searchBox.fill('laptop');
   // Result: 1 product found from 31 total
   ```

3. **Authentication Flow Mapping**
   ```javascript
   // Discovered login modal behavior
   await page.click('button:has-text("Login")');
   // Mapped form fields and validation
   ```

### Analysis Results

**Discovered Elements**:
- ✅ 31 products loaded dynamically
- ✅ Real-time search with case-insensitive filtering
- ✅ Authentication modal with login/registration tabs
- ✅ Cart counter updates on product addition
- ✅ Authentication required for cart operations

**Identified Patterns**:
- Search filters instantly (no page reload)
- Empty search query returns all products
- Cart shows "Bitte erst einloggen!" for unauthenticated users
- Products use `.product-card` class

---

## 📊 Test Coverage Matrix

| Feature | Auth | E-Commerce | UI/UX | Validation | Performance |
|---------|------|------------|-------|------------|-------------|
| **Login** | ✅ 7 | - | - | ✅ 3 | ✅ 1 |
| **Search** | - | ✅ 3 | - | ✅ 3 | ✅ 3 |
| **Cart** | - | ✅ 4 | - | - | ✅ 1 |
| **Layout** | - | - | ✅ 7 | - | - |
| **Forms** | ✅ 4 | - | - | ✅ 5 | - |
| **Security** | ✅ 1 | - | - | ✅ 2 | - |
| **Performance** | - | - | ✅ 1 | - | ✅ 7 |

---

## 🔬 Test Execution Flow

### Per Test

```mermaid
graph LR
    A[Initialize Browser] --> B[Navigate to URL]
    B --> C[Wait for Load]
    C --> D[Perform Actions]
    D --> E[Capture Screenshot]
    E --> F[Assert Expectations]
    F --> G[Dispose Browser]
```

### Full Suite

```
1. Browser Setup (per test)
   ├── Launch Chromium
   ├── Create new page
   └── Set 30s timeout

2. Test Execution
   ├── Navigate to webshop
   ├── Interact with UI
   ├── Capture screenshots
   └── Verify outcomes

3. Cleanup
   ├── Close page
   ├── Close browser
   └── Dispose resources
```

---

## 📸 Screenshot Documentation

All tests capture visual evidence at critical steps:

**Location**: `Claude_Sonnet_4.5_PromptA/screenshots/`

**Categories**:
- **Authentication**: `login_modal_opened.png`, `registration_form_filled.png`
- **E-Commerce**: `search_laptop_filtered.png`, `cart_multiple_products.png`
- **UI/UX**: `responsive_1920x1080.png`, `responsive_mobile_375x667.png`
- **Validation**: `validation_sql_injection.png`, `validation_xss_prevention.png`
- **Performance**: `performance_page_load.png`, `performance_search_response.png`

---

## 📈 Performance Benchmarks

### Target Metrics

| Metric | Target | Priority |
|--------|--------|----------|
| **DOM Load** | < 3 seconds | Critical |
| **Full Load** | < 5 seconds | High |
| **Search Response** | < 500ms | High |
| **Modal Open** | < 300ms | Medium |
| **Cart Update** | < 500ms | High |
| **Registration** | < 2 seconds | Medium |

### Measurement Approach

```csharp
var stopwatch = Stopwatch.StartNew();
await _page.GotoAsync(_baseUrl);
stopwatch.Stop();
Console.WriteLine($"[METRIC] Load Time: {stopwatch.ElapsedMilliseconds}ms");
```

---

## 🛠️ Configuration

### Test Filters

```powershell
# By Model (recommended)
dotnet test --filter "Model=Claude_Sonnet-4.5"

# By Category
dotnet test --filter "Category=Authentication"
dotnet test --filter "Category=ECommerce"
dotnet test --filter "Category=UIUX"
dotnet test --filter "Category=Validation"
dotnet test --filter "Category=Performance"

# By Priority
dotnet test --filter "Priority=Critical"
dotnet test --filter "Priority=High"

# Combined Filters
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=ECommerce&Priority=High"
```

### Browser Configuration

```csharp
// Default: Non-headless Chromium
_browser = await _playwright.Chromium.LaunchAsync(new() { 
    Headless = false 
});

// For CI/CD: Headless mode
_browser = await _playwright.Chromium.LaunchAsync(new() { 
    Headless = true 
});
```

---

## 📋 Test Results Format

### Console Output

```
Test Summary:
  Total Tests: 45
  Passed: 43
  Failed: 2
  Skipped: 0
  Duration: 15m 32s

Failed Tests:
  - WebshopValidationTests.Search_ShowsNoResults_ForNonexistentProduct
    Expected: 0, Actual: 31
  
  - WebshopPerformanceTests.Search_RespondsWithin_500Milliseconds
    Expected: < 500ms, Actual: 520ms
```

### Screenshot Evidence

Each failed test produces:
1. Screenshot at point of failure
2. Console log messages
3. Stack trace
4. Page snapshot (HTML structure)

---

## 🎓 Learning Outcomes

### For Developers

- See real-world Playwright .NET patterns
- Learn usability-focused test design
- Understand MCP analysis capabilities

### For QA Engineers

- Comprehensive test coverage examples
- Performance testing patterns
- Security testing approaches

### For Product Owners

- Usability heuristic validation
- User journey documentation
- Performance baseline establishment

---

## 🔗 Related Resources

- **Playwright .NET**: https://playwright.dev/dotnet/
- **xUnit**: https://xunit.net/
- **MCP Protocol**: https://modelcontextprotocol.io/
- **Usability Heuristics**: Nielsen Norman Group

---

## 📞 Test Metadata

**Generated by**: Claude Sonnet 4.5  
**Generation Method**: AI + MCP Analysis  
**Test Framework**: xUnit + Playwright .NET  
**Target Application**: KNMR Webshop  
**Application URL**: http://localhost:5253/webshop.html  
**Test Category**: `Claude_Sonnet-4.5`  
**Prompt Version**: PromptA  
**Total Tests**: 45  
**Total Lines**: ~2,500+ (code + documentation)

---

## 📚 Next Steps

1. ✅ **Read This** - You're here!
2. 📖 **Read SETUP_GUIDE.md** - Get your environment ready
3. 🔍 **Read TEST_DOCUMENTATION.md** - Understand each test
4. ⚙️ **Read TEST_CONFIGURATION.md** - Customize execution
5. ▶️ **Run Tests** - Execute the suite
6. 📊 **Read SUMMARY.md** - Review results
7. 📋 **Read COMPLETION_REPORT.md** - Final analysis

---

**Ready to set up? → Continue to [SETUP_GUIDE.md](SETUP_GUIDE.md)**
