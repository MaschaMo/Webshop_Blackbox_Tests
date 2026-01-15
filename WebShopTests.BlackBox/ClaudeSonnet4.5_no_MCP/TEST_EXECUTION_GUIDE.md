# Test Execution Guide

## Quick Start

### 1. Install Playwright Browsers
```powershell
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox
dotnet build
cd bin\Debug\net9.0
pwsh playwright.ps1 install
```

### 2. Start Your Webshop
Make sure your webshop is running on `http://localhost:5253/webshop.html`

### 3. Run All Tests
```powershell
cd C:\Users\MMosel\Webshop_Blackbox_Tests
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## Run Specific Test Categories

### Exploratory Tests
```powershell
dotnet test --filter "Category=Exploratory"
```

### Accessibility Tests
```powershell
dotnet test --filter "Category=Accessibility"
```

### Shopping Cart Tests
```powershell
dotnet test --filter "Category=ShoppingCart"
```

### Form Validation Tests
```powershell
dotnet test --filter "Category=FormValidation"
```

### Responsive Design Tests
```powershell
dotnet test --filter "Category=Responsive"
```

## Run Specific Test
```powershell
dotnet test --filter "FullyQualifiedName~WebshopExploratoryTests.Test01_HomePage_ShouldLoad_Successfully"
```

## Verbose Output
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"
```

## Generate Test Report
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx;LogFileName=test-results.trx"
```

## Test Results Location
- Screenshots: `test-results/screenshots/`
- Videos: `test-results/videos/`
- Traces: `test-results/traces/`
- HTML snapshots: `test-results/html/`
- Console logs: `test-results/logs/`

## View Playwright Traces
```powershell
pwsh bin\Debug\net9.0\playwright.ps1 show-trace test-results\traces\[trace-file].zip
```

## Troubleshooting

### Tests Fail with "Browser not found"
```powershell
pwsh WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 install
```

### Tests Timeout
- Verify webshop is running: `http://localhost:5253/webshop.html`
- Increase timeout in `BasePage.cs`

### Port Already in Use
- Change the port in test files
- Or stop the process using port 5253

## Environment Variables

### Custom Base URL
```powershell
$env:WEBSHOP_BASE_URL="http://localhost:8080"
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Headless Mode (default: true)
```powershell
$env:HEADLESS="false"  # Run with visible browser
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## Test Coverage

Total Tests: **75+** comprehensive black box tests

### Test Breakdown
- ✅ **Exploratory Tests**: 15 tests - Automatic element discovery and navigation
- ✅ **Accessibility Tests**: 15 tests - ARIA, keyboard navigation, alt texts
- ✅ **Shopping Cart Tests**: 11 tests - Add, remove, update cart items
- ✅ **Form Validation Tests**: 15 tests - Required fields, email, phone validation
- ✅ **Responsive Tests**: 15 tests - Multi-viewport, touch targets, mobile menu
- ✅ **Negative Tests**: Included in form validation and cart tests

## Continuous Integration

See `.github-workflows-example.yml` for GitHub Actions configuration.

## Best Practices

1. **Run tests in order**: Start with exploratory tests to understand the application
2. **Check screenshots**: Always review screenshots when tests fail
3. **Use traces**: Playwright traces are invaluable for debugging
4. **Isolate failures**: Run failed tests individually to diagnose issues
5. **Keep updated**: Regularly update Playwright browsers

## Performance Tips

- Run tests in parallel: `dotnet test --parallel`
- Limit video recording: Only on failure
- Clean up old results: Screenshots and traces can accumulate

## Support

For issues:
1. Check test-results for screenshots and traces
2. Review console logs in test-results/logs/
3. Run with `--logger "console;verbosity=detailed"`
4. Check that webshop is accessible at the configured URL

---
**Last Updated**: January 2026
**Test Framework**: Playwright for .NET + xUnit
**Category**: Claude Sonnet 4.5 (No MCP)
