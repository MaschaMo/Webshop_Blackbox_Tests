# Quick Start Guide - Webshop Black Box Tests

## ⚡ Quick Start (5 Minutes)

### 1. Prerequisites Check
```powershell
# Verify .NET is installed
dotnet --version
# Should show: 9.0.x or higher

# Navigate to project directory
cd C:\Users\MMosel\Webshop_Blackbox_Tests
```

### 2. Install Playwright Browsers (First Time Only)
```powershell
# Build the project first
dotnet build

# Install Playwright browsers
pwsh WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 install chromium
```

### 3. Start the Webshop Service
```powershell
# In a separate terminal/command prompt
# Start your webshop on http://localhost:5253
# (Adjust this based on your actual startup command)
```

### 4. Run the Tests
```powershell
# Run all Claude Sonnet 4.5 tests
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## 🎯 Common Test Commands

### Run All Tests
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Run Tests by Category
```powershell
# Homepage tests (19 tests)
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=HomePage"

# Authentication tests (16 tests)
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=LoginPage"

# Shopping cart tests (20 tests)
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=CartPage"

# Checkout tests (19 tests)
dotnet test --filter "Model=Claude_Sonnet-4.5&Page=CheckoutPage"

# Complete workflows (8 tests)
dotnet test --filter "Model=Claude_Sonnet-4.5&Type=Integration"

# Accessibility tests (22 tests)
dotnet test --filter "Model=Claude_Sonnet-4.5&Category=Accessibility"
```

### Run Specific Tests
```powershell
# Run a specific test by name
dotnet test --filter "FullyQualifiedName~HomePage_ShouldLoadSuccessfully"

# Run all tests containing "Search" in the name
dotnet test --filter "Model=Claude_Sonnet-4.5&FullyQualifiedName~Search"
```

## 📊 Test Execution Options

### Verbose Output
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"
```

### Generate Test Report
```powershell
# With TRX logger (Visual Studio format)
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx;LogFileName=test-results.trx"

# With HTML logger (requires additional package)
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "html;LogFileName=test-results.html"
```

### Run in Parallel (Faster)
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --parallel
```

### Run with Coverage
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --collect:"XPlat Code Coverage"
```

## 🎬 Video and Screenshots

### Enable Video Recording for All Tests
Videos are automatically recorded to the `videos/` directory.

### View Test Failures
After test failures:
1. Check `test-results/` for screenshots
2. Check `videos/` for video recordings
3. Review test output for error details

## 🔧 Configuration

### Change Base URL
Edit the `BaseUrl` constant in test files:
```csharp
private const string BaseUrl = "http://localhost:5253/webshop.html";
```

### Change Viewport Size
Modify `ContextOptions()` in test classes:
```csharp
public override BrowserNewContextOptions ContextOptions()
{
    return new BrowserNewContextOptions
    {
        ViewportSize = new ViewportSize { Width = 1280, Height = 720 }
    };
}
```

### Change Browser
Tests default to Chromium. To use Firefox or WebKit:
```powershell
# Install other browsers
pwsh WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 install firefox
pwsh WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 install webkit
```

Then modify test class to inherit from appropriate base:
```csharp
public class MyTests : PageTest // Uses Chromium by default
// Or use: Browser-specific approaches via Playwright configuration
```

## 📈 Expected Results

### Test Summary (Total: 104 tests)
- ✅ Homepage Tests: 19 tests
- ✅ Authentication Tests: 16 tests  
- ✅ Shopping Cart Tests: 20 tests
- ✅ Checkout Tests: 19 tests
- ✅ End-to-End Workflows: 8 tests
- ✅ Accessibility Tests: 22 tests

### Typical Execution Time
- Full suite: ~3-5 minutes
- Per category: ~30-60 seconds

## ❗ Troubleshooting

### Issue: "No test matches the given testcase filter"
**Solution**: Check that you're using the correct model name:
```powershell
# Correct
dotnet test --filter "Model=Claude_Sonnet-4.5"

# Note: It's "Claude_Sonnet-4.5" not "ClaudeSonnet45"
```

### Issue: Tests fail with "Target closed" error
**Solution**: Ensure webshop is running on http://localhost:5253

### Issue: "Browser not installed"
**Solution**: Run the browser install command:
```powershell
pwsh WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 install
```

### Issue: Slow test execution
**Solutions**:
1. Run fewer tests at once
2. Use `--parallel` flag
3. Reduce video recording quality or disable
4. Close other applications

### Issue: Random test failures
**Solutions**:
1. Increase wait times in Page Objects
2. Check for race conditions
3. Ensure webshop is stable
4. Run tests individually to identify flaky tests

## 🔍 Debug Mode

### Run Single Test in Headed Mode
For debugging specific tests, you can run in headed mode (browser visible):

Temporarily modify the test:
```csharp
[Fact]
public async Task MyTest()
{
    // Add at the start of the test
    await Page.Context.Browser?.CloseAsync();
    var playwright = await Playwright.CreateAsync();
    var browser = await playwright.Chromium.LaunchAsync(new() 
    { 
        Headless = false,
        SlowMo = 1000 // Slow down actions by 1 second
    });
    var context = await browser.NewContextAsync(new() 
    { 
        ViewportSize = new ViewportSize { Width = 1920, Height = 1080 } 
    });
    var page = await context.NewPageAsync();
    
    // Your test code using 'page'
}
```

### Enable Playwright Inspector
```powershell
$env:PWDEBUG=1
dotnet test --filter "FullyQualifiedName~YourTestName"
```

## 📝 Test Maintenance

### Update Tests When UI Changes
1. Identify failing tests
2. Update corresponding Page Object (not tests)
3. Re-run tests to verify

### Add New Tests
1. Choose appropriate test file or create new
2. Add `[Trait("Model", TestCategories.ClaudeSonnet45)]`
3. Follow AAA pattern
4. Use descriptive `DisplayName`

## 🎓 Next Steps

1. **Review Test Results**: Check which tests pass/fail
2. **Watch Videos**: Review recorded videos for failures
3. **Analyze Coverage**: Identify untested scenarios
4. **Compare with Other LLMs**: Run tests from other model folders
5. **Extend Tests**: Add new test cases as needed

## 📞 Getting Help

- Check README.md for detailed documentation
- Review Page Object classes for available methods
- Examine existing tests for patterns
- Check Playwright documentation: https://playwright.dev/dotnet/

---

**Happy Testing! 🚀**
