# Quick Reference - Test Commands

## 🚀 Essential Commands

### First Time Setup
```powershell
# Navigate to project directory
cd C:\Users\MMosel\Webshop_Blackbox_Tests

# Build the project
dotnet build

# Install Playwright browsers
cd WebShopTests.BlackBox\bin\Debug\net9.0
pwsh playwright.ps1 install chromium

# Return to root
cd ..\..\..\..
```

### Run All Claude Sonnet 4.5 Tests
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## 📂 Test Categories

| Category | Command | Tests | Focus Area |
|----------|---------|-------|------------|
| **Exploratory** | `dotnet test --filter "Category=Exploratory"` | 15 | Element discovery, navigation |
| **Accessibility** | `dotnet test --filter "Category=Accessibility"` | 15 | ARIA, keyboard, alt texts |
| **ShoppingCart** | `dotnet test --filter "Category=ShoppingCart"` | 11 | Cart operations |
| **FormValidation** | `dotnet test --filter "Category=FormValidation"` | 15 | Input validation |
| **Responsive** | `dotnet test --filter "Category=Responsive"` | 15 | Multi-viewport testing |

## 🔍 Run Specific Tests

### By Test Name
```powershell
# Run specific test
dotnet test --filter "FullyQualifiedName~Test01_HomePage_ShouldLoad_Successfully"

# Run all tests in a class
dotnet test --filter "FullyQualifiedName~WebshopExploratoryTests"
```

### By Test Pattern
```powershell
# Run all "Test01" tests across all classes
dotnet test --filter "Name~Test01"

# Run all accessibility tests
dotnet test --filter "FullyQualifiedName~AccessibilityTests"
```

## 📊 Output Options

### Verbose Console Output
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"
```

### Generate TRX Report
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx;LogFileName=TestResults.trx"
```

### HTML Report (requires ReportGenerator)
```powershell
# Install ReportGenerator
dotnet tool install -g dotnet-reportgenerator-globaltool

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Generate HTML report
reportgenerator -reports:**/coverage.cobertura.xml -targetdir:coverage-report -reporttypes:Html
```

## 🎯 Common Test Scenarios

### Test Specific Viewport
```powershell
# Mobile tests
dotnet test --filter "Name~Mobile"

# Desktop tests  
dotnet test --filter "Name~Desktop"

# Tablet tests
dotnet test --filter "Name~Tablet"
```

### Test Specific Validation
```powershell
# Email validation
dotnet test --filter "Name~Email"

# Phone validation
dotnet test --filter "Name~Phone"

# XSS tests
dotnet test --filter "Name~XSS"
```

## 🐛 Debugging

### Run Single Test with Full Logging
```powershell
dotnet test --filter "Name=Test01_HomePage_ShouldLoad_Successfully" --logger "console;verbosity=detailed"
```

### View Playwright Trace
```powershell
pwsh WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 show-trace test-results\traces\[trace-file].zip
```

### Run with Visible Browser (Not Headless)
```powershell
# Modify BasePage.cs: Headless = false
# Or set environment variable
$env:HEADLESS="false"
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## 📁 Test Artifacts Locations

| Artifact | Location |
|----------|----------|
| Screenshots | `test-results/screenshots/` |
| Videos | `test-results/videos/` |
| Traces | `test-results/traces/` |
| HTML Snapshots | `test-results/html/` |
| Console Logs | `test-results/logs/` |
| Test Reports | `TestResults/` |

## 🧹 Cleanup

### Clean Build
```powershell
dotnet clean
dotnet build
```

### Remove Test Artifacts
```powershell
Remove-Item -Recurse -Force test-results
Remove-Item -Recurse -Force TestResults
```

### Full Reset
```powershell
# Clean everything
dotnet clean
Remove-Item -Recurse -Force test-results, TestResults
Remove-Item -Recurse -Force **/bin, **/obj

# Rebuild
dotnet restore
dotnet build
```

## ⚙️ Configuration

### Change Base URL
Edit test files or use environment variable:
```powershell
$env:WEBSHOP_BASE_URL="http://localhost:8080"
```

### Change Timeout
Edit `BasePage.cs`:
```csharp
await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
{ 
    Timeout = 60000  // Change to 60 seconds
});
```

### Enable Video Recording
Edit test initialization:
```csharp
RecordVideoDir = "test-results/videos/",
RecordVideoSize = new RecordVideoSize { Width = 1280, Height = 720 }
```

## 📊 Test Statistics

### Count Tests by Category
```powershell
# PowerShell command to count tests
Get-ChildItem -Recurse -Filter "*Tests.cs" | Select-String -Pattern "\[Fact\]", "\[Theory\]" | Measure-Object
```

### List All Test Names
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --list-tests
```

## 🔄 Continuous Integration

### GitHub Actions
```powershell
# Copy example workflow
Copy-Item .github-workflows-example.yml ..\.github\workflows\webshop-tests.yml
```

### Local CI Simulation
```powershell
# Run like CI would
dotnet clean
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release --filter "Model=Claude_Sonnet-4.5" --logger trx
```

## 🎓 Test Examples

### Theory Test with Multiple Data Points
```csharp
[Theory]
[InlineData("invalid")]
[InlineData("invalid@")]
[InlineData("@invalid.com")]
public async Task EmailValidation_Test(string email) { }
```

### Fact Test
```csharp
[Fact]
public async Task Homepage_Should_Load() { }
```

## 💡 Tips & Tricks

### Run Faster (Skip Screenshots)
Comment out screenshot lines in tests temporarily

### Parallel Execution
```powershell
dotnet test --parallel
```

### Run Only Failed Tests
```powershell
# After a test run, rerun only failed tests
dotnet test --filter "FullyQualifiedName~[FailedTestName]"
```

### Watch Mode (Auto-rerun on changes)
```powershell
dotnet watch test --filter "Model=Claude_Sonnet-4.5"
```

## 📞 Quick Troubleshooting

| Issue | Solution |
|-------|----------|
| Browser not found | Run `pwsh playwright.ps1 install` |
| Tests timeout | Check if webshop is running on correct URL |
| Port in use | Change port or stop conflicting process |
| Screenshots not saving | Check write permissions on test-results folder |
| Tests fail intermittently | Increase wait times in BasePage.cs |

## 🎯 Key Files to Know

| File | Purpose |
|------|---------|
| `BasePage.cs` | Common page operations |
| `TestDataGenerator.cs` | Generate test data |
| `ScreenshotHelper.cs` | Screenshot & trace utilities |
| `TestCategories.cs` | Test category constants |

---

**Quick Start**: Build → Install Browsers → Start Webshop → Run Tests

```powershell
cd C:\Users\MMosel\Webshop_Blackbox_Tests
dotnet build
pwsh WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 install
# Start your webshop
dotnet test --filter "Model=Claude_Sonnet-4.5"
```
