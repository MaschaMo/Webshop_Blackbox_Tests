# Test Setup Guide

## Prerequisites

### Required Software

| Software | Version | Check Command |
|----------|---------|---------------|
| **.NET SDK** | 9.0+ | `dotnet --version` |
| **PowerShell** | 5.1+ | `$PSVersionTable.PSVersion` |
| **Playwright** | Latest | Auto-installed with project |

### Verify Installation

```powershell
# Check .NET
dotnet --version
# Expected output: 9.0.xxx

# Check if webshop is running
curl http://localhost:5253/webshop.html
# Expected: HTML response
```

---

## Installation Steps

### 1. Install Playwright Browsers

```powershell
# Navigate to project
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox

# Build project first
dotnet build

# Install Playwright browsers
cd bin\Debug\net9.0
pwsh playwright.ps1 install chromium
```

### 2. Verify Project Structure

```
WebShopTests.BlackBox/
├── Claude_Sonnet_4.5_PromptA/
│   ├── WebshopAuthenticationTests.cs
│   ├── WebshopECommerceFlowTests.cs
│   ├── WebshopUIUXTests.cs
│   ├── WebshopValidationTests.cs
│   ├── WebshopPerformanceTests.cs
│   └── screenshots/ (created during test runs)
├── TestCategories.cs
└── WebShopTests.BlackBox.csproj
```

### 3. Build Project

```powershell
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox
dotnet build
```

**Expected Output**:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

---

## Running Tests

### Basic Execution

```powershell
# Run all Claude Sonnet 4.5 tests
dotnet test --filter "Model=Claude_Sonnet-4.5"

# Run with detailed output
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"

# Run with minimal output
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=minimal"
```

### Category-Specific Execution

```powershell
# Authentication tests (7 tests, ~2-3 minutes)
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Authentication"

# E-Commerce tests (8 tests, ~3-4 minutes)
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=ECommerce"

# UI/UX tests (11 tests, ~4-5 minutes)
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=UIUX"

# Validation tests (11 tests, ~4-5 minutes)
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Validation"

# Performance tests (8 tests, ~2-3 minutes)
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Performance"
```

### Priority-Based Execution

```powershell
# Critical tests only (fastest)
dotnet test --filter "Model=Claude_Sonnet-4.5&Priority=Critical"

# High priority tests
dotnet test --filter "Model=Claude_Sonnet-4.5&Priority=High"
```

---

## Configuration

### Test Settings

**Browser Mode**: Non-headless (visible browser)
```csharp
_browser = await _playwright.Chromium.LaunchAsync(new() { Headless = false });
```

**Timeout**: 30 seconds per action
```csharp
_page.SetDefaultTimeout(30000);
```

**Target URL**: `http://localhost:5253/webshop.html`

### Change to Headless Mode (CI/CD)

Edit each test file's `InitializeAsync` method:

```csharp
// Change from:
_browser = await _playwright.Chromium.LaunchAsync(new() { Headless = false });

// To:
_browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
```

---

## Troubleshooting

### Issue: Browsers Not Installed

**Error**: `Browser not found`

**Solution**:
```powershell
cd bin\Debug\net9.0
pwsh playwright.ps1 install
```

### Issue: Webshop Not Running

**Error**: `net::ERR_CONNECTION_REFUSED`

**Solution**: Start the webshop application first:
```powershell
# Ensure webshop is running at http://localhost:5253/webshop.html
```

### Issue: Port Already in Use

**Error**: Tests fail due to browser conflicts

**Solution**: Close other browser instances or Chrome DevTools

### Issue: Permission Denied

**Error**: Cannot access screenshot directory

**Solution**:
```powershell
# Create screenshots directory manually
New-Item -Path "Claude_Sonnet_4.5_PromptA\screenshots" -ItemType Directory -Force
```

### Issue: Tests Timeout

**Error**: `Timeout 30000ms exceeded`

**Causes**:
- Webshop loading slowly
- Browser not responding
- Network issues

**Solutions**:
1. Increase timeout in test files
2. Check webshop performance
3. Run tests individually to identify problematic test

---

## Environment Variables (Optional)

```powershell
# Set custom base URL
$env:WEBSHOP_URL = "http://localhost:5253/webshop.html"

# Set custom timeout (milliseconds)
$env:TEST_TIMEOUT = "60000"
```

---

## First Run Checklist

- [ ] .NET 9.0 SDK installed
- [ ] Webshop running at http://localhost:5253/webshop.html
- [ ] Project builds without errors (`dotnet build`)
- [ ] Playwright browsers installed
- [ ] Can navigate to webshop in regular browser
- [ ] No other automated browsers running
- [ ] Screenshots directory exists or can be created

---

## Expected Results

### Successful Run Indicators

✅ Browser window opens automatically  
✅ Tests run sequentially  
✅ Screenshots appear in `screenshots/` folder  
✅ Console shows test progress  
✅ Final summary shows pass/fail counts  

### Timing Expectations

| Test Suite | Tests | Estimated Time |
|------------|-------|----------------|
| Authentication | 7 | 2-3 minutes |
| E-Commerce | 8 | 3-4 minutes |
| UI/UX | 11 | 4-5 minutes |
| Validation | 11 | 4-5 minutes |
| Performance | 8 | 2-3 minutes |
| **Total** | **45** | **15-20 minutes** |

---

## Post-Execution

### Review Results

```powershell
# Check test results in console output
# Look for: "Test Run Successful" or "Test Run Failed"

# View screenshots
explorer "Claude_Sonnet_4.5_PromptA\screenshots"

# View test results (if using logger)
explorer "TestResults"
```

### Clean Up (Optional)

```powershell
# Remove screenshots
Remove-Item "Claude_Sonnet_4.5_PromptA\screenshots\*" -Force

# Clean build artifacts
dotnet clean
```

---

## Next Steps

After successful setup:

1. ✅ Tests run successfully
2. 📖 Read [TEST_DOCUMENTATION.md](TEST_DOCUMENTATION.md) for test details
3. 📊 Check [SUMMARY.md](SUMMARY.md) for results analysis
4. 🔧 Review [TEST_CONFIGURATION.md](TEST_CONFIGURATION.md) for customization

---

**Setup complete? → Continue to [TEST_DOCUMENTATION.md](TEST_DOCUMENTATION.md)**
