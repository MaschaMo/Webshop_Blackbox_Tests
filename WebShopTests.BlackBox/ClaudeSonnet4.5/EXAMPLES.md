# Test Execution Examples - Claude Sonnet 4.5

This document provides practical examples for running the Webshop Black Box Test Suite.

---

## 📋 Table of Contents
1. [Basic Execution](#basic-execution)
2. [Category-Specific Execution](#category-specific-execution)
3. [Advanced Filtering](#advanced-filtering)
4. [Debugging Techniques](#debugging-techniques)
5. [Report Generation](#report-generation)
6. [Continuous Integration](#continuous-integration)

---

## 🚀 Basic Execution

### Run All Tests
```powershell
# Navigate to project root
cd C:\Users\MMosel\Webshop_Blackbox_Tests

# Run all Claude Sonnet 4.5 tests
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

**Expected Output:**
```
Starting test execution, please wait...
A total of 104 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   104, Skipped:     0, Total:   104
```

### Using PowerShell Script
```powershell
# From the ClaudeSonnet4.5 directory
cd WebShopTests.BlackBox\ClaudeSonnet4.5
.\RunTests.ps1 -Category All
```

---

## 📂 Category-Specific Execution

### 1. Homepage Tests (19 tests)
```powershell
# Method 1: Direct dotnet test
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=HomePage"

# Method 2: PowerShell script
.\RunTests.ps1 -Category HomePage

# Method 3: With verbose output
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=HomePage" --logger "console;verbosity=detailed"
```

**Tests Included:**
- Page loading validation
- Product display
- Search functionality
- Cart operations
- Responsive design

### 2. Authentication Tests (16 tests)
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=LoginPage"
# or
.\RunTests.ps1 -Category Authentication
```

**Tests Included:**
- Login form display
- User registration
- Login validation
- Session management

### 3. Shopping Cart Tests (20 tests)
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=CartPage"
# or
.\RunTests.ps1 -Category Cart
```

**Tests Included:**
- Cart operations
- Quantity management
- Price calculations
- Item removal

### 4. Checkout Tests (19 tests)
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=CheckoutPage"
# or
.\RunTests.ps1 -Category Checkout
```

**Tests Included:**
- Form validation
- Payment methods
- Order summary
- Checkout completion

### 5. End-to-End Workflow Tests (8 tests)
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5&Type=Integration"
# or
.\RunTests.ps1 -Category Workflows
```

**Tests Included:**
- Complete user journeys
- Multi-page flows
- State persistence

### 6. Accessibility Tests (22 tests)
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Accessibility"
# or
.\RunTests.ps1 -Category Accessibility
```

**Tests Included:**
- WCAG compliance
- Keyboard navigation
- Responsive design
- ARIA labels

---

## 🎯 Advanced Filtering

### Run Specific Test by Name
```powershell
# Exact test name
dotnet test --filter "FullyQualifiedName=WebShopTests.BlackBox.ClaudeSonnet45.Tests.HomePageTests.HomePage_ShouldLoadSuccessfully"

# Partial name match
dotnet test --filter "Model=Claude_Sonnet-4.5&FullyQualifiedName~Search"
```

### Run Multiple Categories
```powershell
# Run Homepage and Cart tests
dotnet test --filter "Model=Claude_Sonnet-4.5&(Page=HomePage|Page=CartPage)"

# Run all E2E tests
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=E2E"
```

### Exclude Specific Tests
```powershell
# Run all except accessibility tests
dotnet test --filter "Model=Claude_Sonnet-4.5&Category!=Accessibility"
```

---

## 🔍 Debugging Techniques

### 1. Run Single Test in Verbose Mode
```powershell
dotnet test --filter "FullyQualifiedName~HomePage_ShouldLoadSuccessfully" --logger "console;verbosity=detailed"
```

### 2. Enable Playwright Debug Mode
```powershell
$env:PWDEBUG=1
dotnet test --filter "Model=Claude_Sonnet-4.5&FullyQualifiedName~YourTestName"
```

### 3. Run with Screenshots on All Tests
```powershell
# Configure in test class
# Screenshots automatically captured on failures
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### 4. Increase Timeout for Slow Tests
```powershell
# Set environment variable
$env:PLAYWRIGHT_TIMEOUT=60000
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### 5. Run in Headed Mode (Visible Browser)
Modify test temporarily:
```csharp
[Fact]
public async Task DebugTest()
{
    await using var playwright = await Playwright.CreateAsync();
    await using var browser = await playwright.Chromium.LaunchAsync(new() 
    { 
        Headless = false,
        SlowMo = 1000 
    });
    // ... rest of test
}
```

---

## 📊 Report Generation

### 1. TRX Report (Visual Studio Format)
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx;LogFileName=test-results.trx"
```

**Output Location:** `TestResults/test-results.trx`

### 2. With PowerShell Script
```powershell
.\RunTests.ps1 -Category All -GenerateReport
```

### 3. Custom Report Path
```powershell
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx;LogFileName=TestResults/Run_$timestamp.trx"
```

### 4. Console Output to File
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed" > TestResults/output.log 2>&1
```

---

## ⚡ Performance Optimization

### 1. Parallel Execution
```powershell
# Run tests in parallel (faster)
dotnet test --filter "Model=Claude_Sonnet-4.5" --parallel

# With PowerShell script
.\RunTests.ps1 -Category All -Parallel
```

### 2. Disable Video Recording (Faster)
Modify test class:
```csharp
public override BrowserNewContextOptions ContextOptions()
{
    return new BrowserNewContextOptions
    {
        ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
        // Remove RecordVideoDir to disable video
    };
}
```

### 3. Run Subset for Quick Validation
```powershell
# Run fast tests first
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=HomePage"
```

---

## 🔄 Continuous Integration Examples

### GitHub Actions
```yaml
name: Webshop Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '9.0.x'
      
      - name: Install Playwright
        run: |
          dotnet build
          pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install chromium
      
      - name: Start Webshop
        run: |
          # Start your webshop service
          Start-Process -FilePath "your-webshop.exe" -NoNewWindow
          Start-Sleep -Seconds 5
      
      - name: Run Tests
        run: dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx;LogFileName=test-results.trx"
      
      - name: Upload Test Results
        uses: actions/upload-artifact@v3
        if: always()
        with:
          name: test-results
          path: TestResults/test-results.trx
      
      - name: Upload Videos
        uses: actions/upload-artifact@v3
        if: failure()
        with:
          name: test-videos
          path: videos/
```

### Azure DevOps Pipeline
```yaml
trigger:
  - main

pool:
  vmImage: 'windows-latest'

steps:
- task: UseDotNet@2
  inputs:
    packageType: 'sdk'
    version: '9.0.x'

- powershell: |
    dotnet build
    pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install chromium
  displayName: 'Setup Playwright'

- powershell: |
    # Start webshop
    Start-Process -FilePath "your-webshop.exe"
    Start-Sleep -Seconds 5
  displayName: 'Start Webshop Service'

- task: VSTest@2
  inputs:
    testSelector: 'testAssemblies'
    testAssemblyVer2: '**/*BlackBox.dll'
    searchFolder: '$(System.DefaultWorkingDirectory)'
    testFiltercriteria: 'Model=Claude_Sonnet-4.5'
    runSettingsFile: '$(System.DefaultWorkingDirectory)/test.runsettings'
  displayName: 'Run Tests'

- task: PublishTestResults@2
  inputs:
    testResultsFormat: 'VSTest'
    testResultsFiles: '**/*.trx'
  condition: always()
```

---

## 📋 Common Scenarios

### Scenario 1: Quick Smoke Test
```powershell
# Run core functionality tests only
dotnet test --filter "Model=Claude_Sonnet-4.5&(Page=HomePage|Page=CartPage)"
```

### Scenario 2: Pre-Deployment Validation
```powershell
# Run all workflow tests
.\RunTests.ps1 -Category Workflows -GenerateReport
```

### Scenario 3: Accessibility Audit
```powershell
# Run all accessibility tests
.\RunTests.ps1 -Category Accessibility -Verbose
```

### Scenario 4: New Feature Testing
```powershell
# Run specific feature tests
dotnet test --filter "Model=Claude_Sonnet-4.5&FullyQualifiedName~Checkout"
```

### Scenario 5: Regression Testing
```powershell
# Run all tests with reporting
.\RunTests.ps1 -Category All -GenerateReport -Parallel
```

---

## 🛠️ Troubleshooting Examples

### Issue: Timeout Errors
```powershell
# Increase timeout
$env:PLAYWRIGHT_TIMEOUT=60000
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Issue: Flaky Tests
```powershell
# Run specific test multiple times
for ($i=1; $i -le 5; $i++) {
    Write-Host "Run $i of 5"
    dotnet test --filter "FullyQualifiedName~YourFlakyTest"
}
```

### Issue: Browser Not Found
```powershell
# Reinstall browsers
pwsh WebShopTests.BlackBox/bin/Debug/net9.0/playwright.ps1 install --force
```

### Issue: Service Not Running
```powershell
# Check service before running tests
try {
    Invoke-WebRequest -Uri "http://localhost:5253/webshop.html" -Method Head
    Write-Host "✅ Service is running"
    dotnet test --filter "Model=Claude_Sonnet-4.5"
} catch {
    Write-Host "❌ Service not running. Please start the webshop service."
}
```

---

## 📈 Monitoring and Analysis

### View Recent Test Results
```powershell
# List recent test result files
Get-ChildItem -Path TestResults -Filter "*.trx" | Sort-Object LastWriteTime -Descending | Select-Object -First 5
```

### Count Passed/Failed Tests
```powershell
# Parse TRX file (example)
$trx = [xml](Get-Content "TestResults/test-results.trx")
$counters = $trx.TestRun.ResultSummary.Counters
Write-Host "Total: $($counters.total)"
Write-Host "Passed: $($counters.passed)"
Write-Host "Failed: $($counters.failed)"
```

### View Failed Test Videos
```powershell
# Open videos directory
explorer.exe videos\
```

---

## 🎓 Best Practices

1. **Run Locally First**: Always test locally before CI
2. **Check Service Status**: Verify webshop is running
3. **Use Categories**: Run specific categories during development
4. **Generate Reports**: Always generate reports for CI runs
5. **Review Videos**: Check videos for failed tests
6. **Parallel Execution**: Use for faster feedback
7. **Verbose Mode**: Use when debugging specific issues

---

## 🔗 Quick Reference

### Essential Commands
```powershell
# Run all tests
dotnet test --filter "Model=Claude_Sonnet-4.5"

# Run with reports
.\RunTests.ps1 -Category All -GenerateReport

# Debug single test
$env:PWDEBUG=1; dotnet test --filter "FullyQualifiedName~TestName"

# Parallel execution
dotnet test --filter "Model=Claude_Sonnet-4.5" --parallel
```

---

**For more information, see:**
- [README.md](README.md) - Full documentation
- [QUICKSTART.md](QUICKSTART.md) - Quick start guide
- [TEST_SUMMARY.md](TEST_SUMMARY.md) - Implementation details

---

*Happy Testing! 🚀*
