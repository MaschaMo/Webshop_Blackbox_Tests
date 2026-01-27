# Quick Reference Card

Print this page or keep it open while working with the test suite.

---

## 🚀 Getting Started (Copy & Paste)

```bash
# Navigate to project
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox

# Run all tests
dotnet test

# Run Navigation tests only
dotnet test --filter "Category=Navigation"

# Run Claude Haiku 4.5 tests
dotnet test --filter "Model=Claude_Haiku-4.5"

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"
```

---

## 📊 Test Categories

```
Navigation              ElementDiscovery        FormHandling
ResponsiveDesign        Accessibility           ErrorHandling
Performance             ContentValidation       Security
DataValidation          StateManagement         BrowserInteraction
ContentManipulation     Integration
```

## 🤖 AI Models

```
Claude_Haiku-4.5        Claude_Sonnet-4         Claude_Sonnet-4.5
GPT-4.1                 GPT-5                   Grok_Code_Fast_1
Gemini_2.5
```

---

## 🎯 Common Filter Patterns

```bash
# Single category
dotnet test --filter "Category=FormHandling"

# Multiple categories
dotnet test --filter "Category=Navigation|Category=FormHandling"

# Specific model
dotnet test --filter "Model=Claude_Haiku-4.5"

# Category AND model
dotnet test --filter "Category=FormHandling&Model=Claude_Haiku-4.5"

# NOT condition
dotnet test --filter "Category!=Security"

# Complex filter
dotnet test --filter "(Category=FormHandling|Category=Navigation)&Model=Claude_Haiku-4.5"
```

---

## 📂 File Location

All files saved in:
```
C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\ClaudeHaiku4.5_no_MCP\
```

Test results:
```
bin\Debug\net9.0\test-failures\
  ├── screenshots\    (PNG images)
  ├── videos\         (MP4 videos)
  └── traces\         (ZIP trace files)
```

---

## 🔑 Key Methods (BasePage Class)

```csharp
// Navigation
await _basePage.NavigateAsync();

// Element Discovery
var clickables = await _basePage.GetAllClickableElementsAsync();
var forms = await _basePage.GetAllFormFieldsAsync();

// Form Interaction
await _basePage.SafeFillAsync("selector", "value");
await _basePage.SafeClickAsync("selector");

// Artifacts
await _basePage.TakeScreenshotAsync("testName");
await _basePage.StartTraceAsync("testName");
await _basePage.StopTraceAsync("testName");

// Utilities
var title = await _basePage.GetPageTitleAsync();
var url = _basePage.GetCurrentUrl();
bool isAccessible = await _basePage.IsKeyboardNavigableAsync("selector");
```

---

## 📚 Test Data Generators

```csharp
TestDataGenerator.GenerateEmail()                    // test.12345@example.com
TestDataGenerator.GenerateInvalidEmails()            // notanemail, etc.
TestDataGenerator.GeneratePhoneNumber()              // 555XXXXXXXX
TestDataGenerator.GenerateCreditCardNumber()         // 4532015112830366
TestDataGenerator.GenerateAddress()                  // 1234 Main Street
TestDataGenerator.GenerateCity()                     // New York, Los Angeles, etc.
TestDataGenerator.GenerateZipCode()                  // 12345
TestDataGenerator.GenerateQuantity()                 // 1-10
TestDataGenerator.GenerateLongText(1000)             // 1000 random characters
TestDataGenerator.GenerateUnicodeText()              // Chinese, Japanese, Russian
TestDataGenerator.GenerateSpecialCharacters()        // !@#$%^&*()
TestDataGenerator.GenerateSQLInjectionPayloads()     // '; DROP TABLE...
TestDataGenerator.GenerateXSSPayloads()              // <script>alert(1)</script>
```

---

## 🛠️ Helper Classes Quick Access

### FormHelper
```csharp
await FormHelper.FillFormFieldByLabelAsync(_page, "Email", "test@example.com");
await FormHelper.SelectDropdownByTextAsync(dropdown, "Option");
await FormHelper.CheckCheckboxByLabelAsync(_page, "Agree");
await FormHelper.SubmitFormByButtonAsync(_page, "Submit");
var errors = await FormHelper.GetFormErrorsAsync(_page);
```

### AccessibilityHelper
```csharp
bool accessible = await AccessibilityHelper.IsKeyboardAccessibleAsync(locator);
bool validHierarchy = await AccessibilityHelper.HasValidHeadingHierarchyAsync(_page);
var landmarks = await AccessibilityHelper.GetAriaLandmarksAsync(_page);
```

### PlaywrightAssertions
```csharp
await PlaywrightAssertions.AssertElementIsInteractableAsync(locator);
await PlaywrightAssertions.AssertElementHasTextAsync(locator, "expected");
await PlaywrightAssertions.AssertElementHasAttributeAsync(locator, "attr", "value");
await PlaywrightAssertions.AssertElementHasClassAsync(locator, "class-name");
await PlaywrightAssertions.AssertPageContainsElementAsync(_page, "selector");
```

---

## 📋 FluentAssertions Quick Reference

```csharp
// Strings
string.Should().NotBeNullOrEmpty();
string.Should().Contain("text");
string.Should().StartWith("prefix");
string.Should().EndWith("suffix");

// Collections
list.Should().NotBeEmpty();
list.Should().HaveCount(5);
list.Should().Contain(item);

// Numbers
number.Should().BeLessThan(100);
number.Should().BeGreaterThan(0);
number.Should().Be(42);

// Booleans
bool.Should().BeTrue();
bool.Should().BeFalse();

// Exceptions
action.Should().Throw<PlaywrightException>();
```

---

## 📖 Documentation Files

| File | Purpose | Read Time |
|------|---------|-----------|
| INDEX.md | Navigation & quick lookup | 5 min |
| README.md | Complete overview | 15 min |
| TEST_EXECUTION_GUIDE.md | How to run tests | 10 min |
| API_REFERENCE.md | All methods documented | 15 min |
| CONFIGURATION.md | Setup & configuration | 10 min |
| PROJECT_SUMMARY.md | Project summary | 10 min |
| QUICK_REFERENCE.md | This file | 2 min |

---

## ⚙️ Key Configuration

### Default Values
| Setting | Value | File |
|---------|-------|------|
| Base URL | http://localhost:5253/webshop.html | BasePage.cs:13 |
| Headless | true | WebShopExploratoryTests.cs:23 |
| Timeout | 5000ms | BasePage.cs |
| Viewports | 1920x1080, 768x1024, 375x667 | Test methods |
| Video Recording | Enabled | Tests |

### Change Configuration
```csharp
// Base URL - BasePage.cs line 13
protected readonly string BaseUrl = "http://new-url:port/page.html";

// Headless mode - WebShopExploratoryTests.cs line 23
_browser = await playwright.Chromium.LaunchAsync(new() { 
    Headless = false  // true = no browser shown, false = browser visible
});

// Timeout - In test method
await locator.WaitForAsync(new LocatorWaitForOptions { Timeout = 10000 });
```

---

## 🐛 Troubleshooting

| Problem | Solution |
|---------|----------|
| Tests timeout | Increase timeout values in test methods |
| Elements not found | Verify CSS selectors match DOM; use `WaitForAsync()` |
| Application not running | Verify URL is correct and app is running |
| Videos not recorded | Check directory permissions; ensure disk space |
| Browsers not installed | Run: `pwsh bin/Debug/net9.0/playwright.ps1 install` |
| NuGet errors | Run: `dotnet restore` |

---

## 📊 Expected Output

When running `dotnet test --filter "Category=Navigation"`:

```
Test Run Successful.

Total tests: 2
  Passed: 2
  Failed: 0
  Skipped: 0

Total time: 5.234 seconds
```

Artifacts created:
- `bin/Debug/net9.0/test-failures/screenshots/Navigate_HomePage...png`
- `bin/Debug/net9.0/test-failures/videos/...webm`
- `bin/Debug/net9.0/test-failures/traces/...zip`

---

## 🎯 Test Structure Template

Copy this template for new tests:

```csharp
[Fact]
[Trait("Category", "YourCategory")]
[Trait("Model", TestCategories.ClaudeHaiku45)]
public async Task Your_Test_Name()
{
    // Arrange - Setup
    await _basePage!.NavigateAsync();
    await _basePage.StartTraceAsync(nameof(Your_Test_Name));
    
    try
    {
        // Act - Execute
        var elements = await _basePage.GetAllClickableElementsAsync();
        
        // Assert - Verify
        elements.Should().NotBeEmpty("Should find elements");
    }
    finally
    {
        await _basePage.StopTraceAsync(nameof(Your_Test_Name));
    }
}
```

---

## 🔗 Navigation

- **Start Here** → [INDEX.md](INDEX.md)
- **How to Run** → [TEST_EXECUTION_GUIDE.md](TEST_EXECUTION_GUIDE.md)
- **Full Docs** → [README.md](README.md)
- **All Methods** → [API_REFERENCE.md](API_REFERENCE.md)
- **Setup** → [CONFIGURATION.md](CONFIGURATION.md)
- **Summary** → [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md)
- **Quick Ref** → [QUICK_REFERENCE.md](QUICK_REFERENCE.md) (this file)

---

## ✅ Verification Checklist

- [ ] .NET 9.0 installed (`dotnet --version`)
- [ ] Application running (`curl http://localhost:5253/webshop.html`)
- [ ] NuGet restored (`dotnet restore`)
- [ ] Can run: `dotnet test --filter "Category=Navigation"`
- [ ] See 2 tests passing
- [ ] Artifacts in `bin/Debug/net9.0/test-failures/`

---

## 💡 Tips & Tricks

1. **Run tests faster** - Use `--filter` to run specific tests
2. **Debug failures** - Check trace files with: `npx playwright show-trace trace-file.zip`
3. **See browser** - Change `Headless = false` in WebShopExploratoryTests.cs
4. **Batch testing** - Use scripts to run multiple model tests
5. **Save space** - Delete old artifacts: `rm -r bin/Debug/net9.0/test-failures/`
6. **Get reports** - Use: `dotnet test --logger "trx;LogFileName=results.trx"`

---

## 🚀 One-Liners

```bash
# Run all tests with output
dotnet test --logger "console;verbosity=detailed"

# Run and save results
dotnet test --logger "trx;LogFileName=results.trx"

# Run Navigation tests
dotnet test --filter "Category=Navigation"

# Run specific model
dotnet test --filter "Model=Claude_Haiku-4.5"

# Run form tests for Haiku
dotnet test --filter "Category=FormHandling&Model=Claude_Haiku-4.5"

# Clean project
dotnet clean

# Full test cycle
dotnet clean && dotnet restore && dotnet test
```

---

**Print this page or save as bookmark for quick reference while testing!**

**Last Updated:** January 27, 2026
