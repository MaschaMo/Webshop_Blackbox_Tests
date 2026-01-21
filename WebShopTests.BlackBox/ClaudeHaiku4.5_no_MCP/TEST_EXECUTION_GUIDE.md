# Test Execution Guide - Claude Haiku 4.5

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Initial Setup](#initial-setup)
3. [Running Tests](#running-tests)
4. [Understanding Test Results](#understanding-test-results)
5. [Debugging Failed Tests](#debugging-failed-tests)
6. [Advanced Usage](#advanced-usage)

---

## Prerequisites

### Required Software

1. **.NET 9.0 SDK**
   - Download from: https://dotnet.microsoft.com/download/dotnet/9.0
   - Verify installation: `dotnet --version`

2. **PowerShell** (Windows)
   - Should be pre-installed on Windows
   - Verify: `pwsh --version`

3. **Webshop Application**
   - Must be running on http://localhost:5253/webshop.html
   - Verify by opening URL in browser

### Installation Checklist

```powershell
# Check .NET version
dotnet --version
# Expected: 9.0.x or higher

# Navigate to project
cd C:\Users\MMosel\Webshop_Blackbox_Tests

# Restore NuGet packages
dotnet restore

# Build project
dotnet build

# Install Playwright browsers (IMPORTANT!)
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

---

## Initial Setup

### Step 1: Verify Project Structure

Ensure the following directory exists with all files:
```
C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\ClaudeHaiku4.5_no_MCP\
├── PageObjects/
│   ├── BasePage.cs
│   ├── HomePageModel.cs
│   ├── CartPageModel.cs
│   └── CheckoutPageModel.cs
├── Helpers/
│   ├── ScreenshotHelper.cs
│   └── TestDataGenerator.cs
└── Tests/
    ├── WebshopExploratoryTests.cs
    ├── FormValidationTests.cs
    ├── AccessibilityTests.cs
    ├── ResponsiveTests.cs
    └── ShoppingCartTests.cs
```

### Step 2: Start Webshop Application

Before running tests, ensure the webshop is accessible:

1. Start your webshop application
2. Verify it's running on http://localhost:5253/webshop.html
3. Open the URL in a browser to confirm it loads

### Step 3: First Test Run

Run a simple test to verify everything works:

```powershell
cd C:\Users\MMosel\Webshop_Blackbox_Tests

# Run a single test
dotnet test --filter "FullyQualifiedName~Test01_HomePage_Should_Load_Successfully"
```

If this succeeds, your setup is complete! ✅

---

## Running Tests

### Run All Claude Haiku 4.5 Tests

```powershell
dotnet test --filter "Model=Claude_Haiku-4.5"
```

**Expected Duration**: 12-16 minutes for all 50 tests

### Run Tests by Category

#### 1. Exploratory Tests (10 tests, ~2-3 min)
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Exploratory"
```

**Tests include**:
- Homepage loading
- Element discovery
- Navigation
- Product listing
- Shopping flow
- Search
- Image verification
- Performance

#### 2. Form Validation Tests (10 tests, ~2-3 min)
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5&Category=FormValidation"
```

**Tests include**:
- Valid data submission
- Empty form validation
- Invalid email
- Boundary values
- XSS prevention
- SQL injection prevention
- Character limits

#### 3. Accessibility Tests (10 tests, ~2-3 min)
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Accessibility"
```

**Tests include**:
- Alt text verification
- Form labels
- Keyboard navigation
- ARIA roles
- Color contrast
- Heading structure
- Accessible names

#### 4. Responsive Tests (10 tests, ~3-4 min)
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5&Category=Responsive"
```

**Tests include**:
- Desktop (1920x1080)
- Tablet (768x1024)
- Mobile iPhone (375x667)
- Mobile Android (414x896)
- Touch targets
- Text readability

#### 5. Shopping Cart Tests (10 tests, ~2-3 min)
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5&Category=ShoppingCart"
```

**Tests include**:
- Add products
- Remove items
- Update quantities
- Cart calculations
- Empty cart
- Checkout flow
- Cart persistence

### Run Specific Test

```powershell
# By test name
dotnet test --filter "FullyQualifiedName~Test01_HomePage_Should_Load_Successfully"

# By partial name match
dotnet test --filter "FullyQualifiedName~Add_Product_To_Cart"
```

### Run with Detailed Output

```powershell
dotnet test --filter "Model=Claude_Haiku-4.5" --logger "console;verbosity=detailed"
```

This shows:
- Detailed test execution flow
- Console output from tests
- Element discovery information
- Validation results

---

## Understanding Test Results

### Console Output

After running tests, you'll see:

```
Test run for C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\WebShopTests.BlackBox.dll (.NET 9.0)
Microsoft (R) Test Execution Command Line Tool Version 17.12.0

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    50, Skipped:     0, Total:    50, Duration: 15 min
```

### Test Result Interpretation

| Status | Meaning | Action |
|--------|---------|--------|
| ✅ Passed | Test succeeded | No action needed |
| ❌ Failed | Test encountered an error | Check artifacts and logs |
| ⚠️ Skipped | Test was not executed | Check test filters |

### Test Artifacts

All tests generate artifacts in `test-results/`:

```
test-results/
├── screenshots/
│   ├── WebshopExploratoryTests/
│   │   ├── 01_homepage_loaded.png
│   │   ├── 02_elements_discovered.png
│   │   └── failure_reason.png
│   ├── FormValidationTests/
│   └── ...
├── traces/
│   ├── WebshopExploratoryTests/
│   │   └── trace_20260121_143052.zip
│   └── ...
├── videos/
│   └── video_20260121_143052.webm
└── reports/
    └── test_report_20260121_143052.html
```

### Viewing Screenshots

Screenshots are automatically saved as PNG files:

```powershell
# Open screenshot folder
explorer test-results\screenshots\WebshopExploratoryTests
```

Each test creates numbered screenshots showing step-by-step execution.

### Viewing Traces

Traces provide interactive debugging:

```powershell
# View a trace file
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 show-trace test-results/traces/WebshopExploratoryTests/trace_20260121_143052.zip
```

The trace viewer shows:
- Step-by-step execution
- Network activity
- Console logs
- DOM snapshots
- Screenshots at each step

---

## Debugging Failed Tests

### Step 1: Identify the Failed Test

Console output will show which test failed:

```
[xUnit.net 00:00:15.23]     WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Tests.WebshopExploratoryTests.Test01_HomePage_Should_Load_Successfully [FAIL]
```

### Step 2: Check Console Output

Look for detailed error messages in the console:

```
System.TimeoutException: Timeout 30000ms exceeded.
  at Page.WaitForSelectorAsync(...)
```

### Step 3: Review Screenshots

1. Navigate to the screenshot folder:
   ```powershell
   explorer test-results\screenshots\WebshopExploratoryTests
   ```

2. Look for:
   - Last successful step screenshot
   - Failure screenshot (if captured)

3. Compare screenshots to identify what went wrong

### Step 4: Analyze Trace File

1. Open trace viewer:
   ```powershell
   pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 show-trace test-results/traces/WebshopExploratoryTests/trace_20260121_143052.zip
   ```

2. In the trace viewer:
   - Review the timeline
   - Check network requests (failed requests appear in red)
   - Inspect console logs
   - Examine DOM state at failure point

### Step 5: Re-run Failed Test with Detailed Logging

```powershell
dotnet test --filter "FullyQualifiedName~Test01_HomePage_Should_Load_Successfully" --logger "console;verbosity=detailed"
```

### Common Issues and Solutions

#### Issue: Test Timeout
```
System.TimeoutException: Timeout 30000ms exceeded
```

**Solution**:
1. Verify webshop is running
2. Check network connectivity
3. Increase timeout in test code if needed

#### Issue: Element Not Found
```
Error: Could not find element matching selector
```

**Solution**:
1. Check if page structure changed
2. Update selectors in PageObjects
3. Verify element is visible

#### Issue: Browser Not Installed
```
Error: Executable doesn't exist at ...
```

**Solution**:
```powershell
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install
```

#### Issue: Application Not Running
```
Error: net::ERR_CONNECTION_REFUSED
```

**Solution**:
1. Start webshop application
2. Verify it's accessible at http://localhost:5253/webshop.html

---

## Advanced Usage

### Running Tests in Parallel

⚠️ **Not recommended** for these tests as they interact with the same application instance.

If needed:
```powershell
dotnet test --filter "Model=Claude_Haiku-4.5" --parallel
```

### Running Tests with Coverage

```powershell
dotnet test --filter "Model=Claude_Haiku-4.5" --collect:"XPlat Code Coverage"
```

### Generating Test Report

```powershell
dotnet test --filter "Model=Claude_Haiku-4.5" --logger "trx;LogFileName=test-results.trx"
```

View report:
```powershell
# Install report generator (once)
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate HTML report
reportgenerator -reports:"TestResults\*.trx" -targetdir:"test-results\coverage-report"

# Open report
explorer test-results\coverage-report\index.html
```

### Continuous Integration

For CI/CD pipelines:

```powershell
# Run tests with exit code
dotnet test --filter "Model=Claude_Haiku-4.5" --logger "console;verbosity=minimal" --no-build

# Check exit code
if ($LASTEXITCODE -ne 0) {
    Write-Error "Tests failed"
    exit 1
}
```

### Environment Variables

Set environment variables before running tests:

```powershell
# Set custom base URL
$env:BASE_URL = "http://localhost:8080/webshop.html"

# Run tests
dotnet test --filter "Model=Claude_Haiku-4.5"
```

---

## Test Execution Checklist

Before running tests, ensure:

- [ ] Webshop application is running
- [ ] Application is accessible at http://localhost:5253/webshop.html
- [ ] Playwright browsers are installed
- [ ] No other tests are running
- [ ] Sufficient disk space for test artifacts
- [ ] Network connectivity is stable

After running tests:

- [ ] Review console output for any failures
- [ ] Check test-results/ directory for artifacts
- [ ] Review failed test screenshots
- [ ] Analyze traces for failed tests
- [ ] Document any issues found

---

## Performance Tips

1. **Run specific categories**: Run only the tests you need for faster feedback
2. **Clean artifacts regularly**: Delete old test-results to free disk space
3. **Use headless mode**: Already configured for optimal performance
4. **Monitor resources**: Ensure sufficient CPU and memory

---

## Support and Troubleshooting

### Getting Help

1. **Check artifacts**: Screenshots and traces provide valuable debugging info
2. **Review console output**: Detailed logging shows what went wrong
3. **Verify prerequisites**: Ensure all requirements are met
4. **Check Playwright docs**: https://playwright.dev/dotnet/

### Useful Commands

```powershell
# List all tests
dotnet test --filter "Model=Claude_Haiku-4.5" --list-tests

# Clean build output
dotnet clean

# Rebuild project
dotnet build --no-incremental

# Update Playwright
cd WebShopTests.BlackBox
dotnet add package Microsoft.Playwright --version 1.57.0
pwsh bin/Debug/net9.0/playwright.ps1 install
```

---

**Version**: 1.0  
**Date**: January 2026  
**Model**: Claude Haiku 4.5  
**Total Tests**: 50  
**Framework**: Playwright for .NET 1.57.0
