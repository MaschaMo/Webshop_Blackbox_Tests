# Webshop Black-Box Test Suite - Complete Index & Quick Reference

## 🎯 Start Here

This is your complete automated UI test suite for the webshop application. Everything is documented and ready to use.

### Files Overview

```
📦 ClaudeHaiku4.5_no_MCP/
│
├── 📖 DOCUMENTATION (Read First)
│   ├── README.md ..................... Complete overview & features
│   ├── TEST_EXECUTION_GUIDE.md ....... How to run tests (5 min read)
│   ├── API_REFERENCE.md ............. All methods documented
│   ├── CONFIGURATION.md ............. Setup & configuration
│   ├── PROJECT_SUMMARY.md ........... This-file-like overview
│   └── INDEX.md ..................... You are here!
│
├── 🧪 TEST CODE
│   ├── WebShopExploratoryTests.cs ... Main test suite (16 tests)
│   └── WebShopAdvancedTests.cs ...... Advanced tests (13 tests)
│
├── 📁 Pages/
│   └── BasePage.cs .................. Core page object class
│
└── 📁 Utilities/
    └── TestHelpers.cs ............... Test data generators & helpers
```

---

## 📋 What You Have

### Total Test Code: **29 Tests** organized in **8 Main Categories**

| Category | Tests | Purpose |
|----------|-------|---------|
| **Navigation** | 2 | Page loading & navigation |
| **Element Discovery** | 2 | Auto-discover UI elements |
| **Form Handling** | 2 | Form interaction & validation |
| **Responsive Design** | 3 | Multi-viewport testing |
| **Accessibility** | 2 | WCAG compliance checks |
| **Error Handling** | 2 | Edge case handling |
| **Performance** | 1 | Load time metrics |
| **Content Validation** | 2 | Page content validation |

### Plus Advanced Tests

| Category | Tests | Purpose |
|----------|-------|---------|
| **Security** | 3 | SQL injection, XSS, special chars |
| **Data Validation** | 3 | Boundary testing, data types |
| **State Management** | 2 | State persistence, navigation |
| **Browser Interaction** | 3 | Resize, zoom, right-click |
| **Content Manipulation** | 2 | DOM & dynamic content |
| **Performance Analysis** | 2 | Performance metrics |
| **Integration** | 1 | Full user journey |

---

## 🚀 Quick Start (5 Minutes)

### Step 1: Verify Prerequisites
```bash
# Check .NET 9.0
dotnet --version

# Check application is running
curl http://localhost:5253/webshop.html
```

### Step 2: Navigate to Project
```bash
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox
```

### Step 3: Run Tests
```bash
# All tests
dotnet test

# Or specific category
dotnet test --filter "Category=Navigation"

# Or specific model
dotnet test --filter "Model=Claude_Haiku-4.5"
```

### Step 4: View Results
Check: `bin/Debug/net9.0/test-failures/`
- Screenshots: `screenshots/`
- Videos: `videos/`
- Traces: `traces/`

**✓ Done!** Your tests are running.

---

## 📖 Documentation Guide

### For Quick Setup
→ Read [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md) (5-10 minutes)

### For Complete Understanding
→ Read [README.md](README.md) (15-20 minutes)

### For Using Test Methods
→ Read [API_REFERENCE.md](API_REFERENCE.md) (reference)

### For Changing Configuration
→ Read [CONFIGURATION.md](CONFIGURATION.md) (reference)

### For Project Overview
→ Read [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md) (10 minutes)

---

## 🎓 Key Concepts

### Test Structure
All tests follow this pattern:

```csharp
[Fact]
[Trait("Category", "Navigation")]
[Trait("Model", TestCategories.ClaudeHaiku45)]
public async Task Test_Name()
{
    // 1. Arrange - Setup test
    await _basePage.NavigateAsync();
    
    // 2. Act - Execute actions
    var clickables = await _basePage.GetAllClickableElementsAsync();
    
    // 3. Assert - Verify results
    clickables.Should().NotBeEmpty();
}
```

### Core Classes

**BasePage** ([Pages/BasePage.cs](Pages/BasePage.cs))
- Navigation: `NavigateAsync()`
- Element Discovery: `GetAllClickableElementsAsync()`, `GetAllFormFieldsAsync()`
- Form Interaction: `SafeFillAsync()`, `SafeClickAsync()`
- Artifacts: `TakeScreenshotAsync()`, `StartTraceAsync()`

**TestDataGenerator** ([Utilities/TestHelpers.cs](Utilities/TestHelpers.cs))
- Email: `GenerateEmail()`, `GenerateInvalidEmails()`
- Numbers: `GeneratePhoneNumber()`, `GenerateQuantity()`
- Complex: `GenerateLongText()`, `GenerateUnicodeText()`
- Security: `GenerateSQLInjectionPayloads()`, `GenerateXSSPayloads()`

**Helper Classes** ([Utilities/TestHelpers.cs](Utilities/TestHelpers.cs))
- `FormHelper` - Form interactions
- `AccessibilityHelper` - Accessibility checks
- `PlaywrightAssertions` - Custom assertions

---

## 🔍 Finding What You Need

### "How do I..."

| Question | Answer |
|----------|--------|
| Run all tests? | `dotnet test` → [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md#basic-commands) |
| Run specific category? | `dotnet test --filter "Category=FormHandling"` → [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md#run-specific-test-category) |
| Run specific model? | `dotnet test --filter "Model=Claude_Haiku-4.5"` → [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md#run-tests-for-specific-ai-model) |
| Change base URL? | Edit [Pages/BasePage.cs](Pages/BasePage.cs) line 13 → [CONFIGURATION.md](CONFIGURATION.md#base-url-configuration) |
| Use form helpers? | See `FormHelper` class → [API_REFERENCE.md](API_REFERENCE.md#formhelper) |
| Generate test data? | See `TestDataGenerator` → [API_REFERENCE.md](API_REFERENCE.md#testdatagenerator) |
| Check accessibility? | See `AccessibilityHelper` → [API_REFERENCE.md](API_REFERENCE.md#accessibilityhelper) |
| Write new test? | Copy existing test → [README.md](README.md#extending-tests) |
| Debug test failure? | Check trace files → [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md#view-playwright-traces) |

---

## 📁 File Descriptions

### Test Files

**WebShopExploratoryTests.cs** (Main Test Suite)
- 16 comprehensive tests
- Categories: Navigation, Discovery, Forms, Responsive, Accessibility, Errors, Performance, Content
- Covers all basic black-box testing scenarios

**WebShopAdvancedTests.cs** (Advanced Tests)
- 13 specialized tests
- Categories: Security, Data Validation, State Management, Browser Interaction, Content, Performance, Integration
- Covers edge cases and advanced scenarios

### Core Classes

**BasePage.cs** (Page Object Base)
- All page interaction methods
- Element discovery automation
- Artifact generation (screenshots, traces)
- Accessibility auditing
- ~240 lines of well-documented code

**TestHelpers.cs** (Utilities)
- `TestDataGenerator` - Generate test data
- `FormHelper` - Form interaction utilities
- `AccessibilityHelper` - Accessibility testing
- `PlaywrightAssertions` - Custom assertions
- ~350 lines of well-documented utilities

### Documentation Files

| File | Length | Purpose |
|------|--------|---------|
| README.md | ~500 lines | Complete feature documentation |
| TEST_EXECUTION_GUIDE.md | ~400 lines | How to run tests, CI/CD integration |
| API_REFERENCE.md | ~400 lines | All methods & classes documented |
| CONFIGURATION.md | ~400 lines | Setup & configuration options |
| PROJECT_SUMMARY.md | ~300 lines | Overview & quick reference |
| INDEX.md | This file | Navigation & quick lookup |

---

## 🎯 Test Traits (Tags)

### Categories for Filtering
```
Navigation
ElementDiscovery
FormHandling
ResponsiveDesign
Accessibility
ErrorHandling
Performance
ContentValidation
Security
DataValidation
StateManagement
BrowserInteraction
ContentManipulation
Integration
```

### Models for Filtering
```
Claude_Haiku-4.5
Claude_Sonnet-4
Claude_Sonnet-4.5
GPT-4.1
GPT-5
Grok_Code_Fast_1
Gemini_2.5
```

### Filter Examples
```bash
# Single category
dotnet test --filter "Category=FormHandling"

# Multiple values
dotnet test --filter "Category=Navigation|Category=FormHandling"

# Specific model
dotnet test --filter "Model=Claude_Haiku-4.5"

# Combined
dotnet test --filter "Category=Navigation&Model=Claude_Haiku-4.5"

# Exclude
dotnet test --filter "Category!=Security"
```

---

## 🔧 Configuration Quick Reference

### Most Common Configurations

#### Change Application URL
**File:** [Pages/BasePage.cs](Pages/BasePage.cs) line 13
```csharp
protected readonly string BaseUrl = "http://localhost:5253/webshop.html";
```

#### Change Headless Mode (for debugging)
**File:** [WebShopExploratoryTests.cs](WebShopExploratoryTests.cs) line 23
```csharp
_browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
```

#### Change Viewport Sizes
**File:** [WebShopExploratoryTests.cs](WebShopExploratoryTests.cs) - Test method
```csharp
[InlineData(1920, 1080)]  // Desktop
[InlineData(768, 1024)]   // Tablet
[InlineData(375, 667)]    // Mobile
```

#### Change Timeout
**File:** Test method parameters
```csharp
await locator.WaitForAsync(new LocatorWaitForOptions { Timeout = 10000 });
```

**More:** See [CONFIGURATION.md](CONFIGURATION.md)

---

## 🚦 Common Commands

### Testing
```bash
# All tests
dotnet test

# With detailed output
dotnet test --logger "console;verbosity=detailed"

# Specific category
dotnet test --filter "Category=Navigation"

# Specific model
dotnet test --filter "Model=Claude_Haiku-4.5"

# Generate report
dotnet test --logger "trx;LogFileName=results.trx"
```

### Cleanup
```bash
# Remove test artifacts
rm -r bin/Debug/net9.0/test-failures/

# Clean project
dotnet clean
```

### Debugging
```bash
# Run with console logging
dotnet test --logger "console;verbosity=detailed"

# Run specific test
dotnet test --filter "FullyQualifiedName~Your_Test_Name"
```

**More:** See [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md)

---

## 📊 Test Statistics

| Metric | Value |
|--------|-------|
| Total Tests | 29 |
| Test Categories | 8 main + 7 advanced |
| Total Code Lines | ~2,000 |
| Documentation Pages | 5 |
| Test Traits | 8 categories + 7 models |
| Helper Classes | 4 |
| Core Methods | 15+ |
| Browser Support | Chromium, Firefox, WebKit |

---

## ✅ Success Checklist

Before you start:
- [ ] Read [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md) (5 min)
- [ ] .NET 9.0 SDK installed
- [ ] Application running on http://localhost:5253/webshop.html
- [ ] NuGet packages restored: `dotnet restore`

First run:
- [ ] Run tests: `dotnet test --filter "Category=Navigation"`
- [ ] See 2 passing tests
- [ ] Check artifacts in `bin/Debug/net9.0/test-failures/`

Customization:
- [ ] Change base URL if needed
- [ ] Configure headless mode (default: on)
- [ ] Add custom test data generators
- [ ] Extend test suite

---

## 🤝 Support Resources

### In This Repository
1. **README.md** - Features & overview
2. **TEST_EXECUTION_GUIDE.md** - How to run tests
3. **API_REFERENCE.md** - All methods & classes
4. **CONFIGURATION.md** - Setup options
5. **PROJECT_SUMMARY.md** - Complete summary
6. **INDEX.md** - This file

### In Test Code
- Every method has XML comments
- Every test has clear structure
- Every class has documentation

### Troubleshooting
- See [TEST_EXECUTION_GUIDE.md#troubleshooting](TEST_EXECUTION_GUIDE.md#troubleshooting)
- Check test output and traces
- Review screenshots from failures

---

## 🎓 Learning Path

### Beginner (30 minutes)
1. Read [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md#quick-start)
2. Run: `dotnet test --filter "Category=Navigation"`
3. Review test output and artifacts
4. Read [README.md](README.md#test-categories) for test overview

### Intermediate (1-2 hours)
1. Read full [README.md](README.md)
2. Review [BasePage.cs](Pages/BasePage.cs) code
3. Run all tests: `dotnet test`
4. Read [API_REFERENCE.md](API_REFERENCE.md) for available methods

### Advanced (2-3 hours)
1. Read [CONFIGURATION.md](CONFIGURATION.md) for setup options
2. Review test implementations in [WebShopExploratoryTests.cs](WebShopExploratoryTests.cs)
3. Extend test suite with custom tests
4. Run comparative tests across AI models

---

## 📝 Quick Notes

- **No MCP Required** - Standalone Playwright for .NET
- **Async/Await** - All operations are asynchronous
- **Page Object Pattern** - Maintainable test structure
- **AI Model Tagging** - Compare different LLMs
- **Comprehensive Logging** - Screenshots, videos, traces
- **29 Tests** - Full black-box coverage
- **Well Documented** - 5 detailed guides + code comments

---

## 🔗 Cross-References

Navigate between documents:

- **README.md**
  - [Test Categories](README.md#test-categories)
  - [BasePage Methods](README.md#basepage-class)
  - [Test Output](README.md#test-output--artifacts)
  - [Extending Tests](README.md#extending-tests)

- **TEST_EXECUTION_GUIDE.md**
  - [Quick Start](TEST_EXECUTION_GUIDE.md#quick-start)
  - [Running Tests](TEST_EXECUTION_GUIDE.md#running-tests)
  - [CI/CD Integration](TEST_EXECUTION_GUIDE.md#continuous-integration)
  - [Troubleshooting](TEST_EXECUTION_GUIDE.md#debugging--troubleshooting)

- **API_REFERENCE.md**
  - [BasePage Class](API_REFERENCE.md#basepage-class)
  - [Test Helpers](API_REFERENCE.md#test-helper-classes)
  - [Common Patterns](API_REFERENCE.md#common-test-patterns)

- **CONFIGURATION.md**
  - [Base URL](CONFIGURATION.md#base-url-configuration)
  - [Browser Settings](CONFIGURATION.md#browser-configuration)
  - [Timeout Settings](CONFIGURATION.md#timeout-configuration)

- **PROJECT_SUMMARY.md**
  - [Features](PROJECT_SUMMARY.md#key-features)
  - [File Reference](PROJECT_SUMMARY.md#file-reference)
  - [Best Practices](PROJECT_SUMMARY.md#best-practices)

---

## 📞 Need Help?

1. **How to Run Tests?** → [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md)
2. **What Methods Are Available?** → [API_REFERENCE.md](API_REFERENCE.md)
3. **How to Configure?** → [CONFIGURATION.md](CONFIGURATION.md)
4. **Test Failing?** → [TEST_EXECUTION_GUIDE.md#troubleshooting](TEST_EXECUTION_GUIDE.md#troubleshooting)
5. **Want Overview?** → [README.md](README.md)

---

## 🎉 You're All Set!

Your complete automated UI test suite is ready. Everything you need is documented.

**Next Step:** Read [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md) and run your first tests!

```bash
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox
dotnet test --filter "Category=Navigation"
```

**Happy Testing! 🚀**

---

**Last Updated:** January 27, 2026  
**Created For:** Claude Haiku 4.5 Testing  
**Technology:** Playwright for .NET (.NET 9.0)
