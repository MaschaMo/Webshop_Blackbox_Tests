# Test Execution Checklist ✓

Use this checklist when running the test suite.

## Pre-Execution Checklist

### Environment Setup
- [ ] **.NET 9.0 SDK** installed
- [ ] **Visual Studio Code** or **Visual Studio** installed
- [ ] **PowerShell** available (Windows)
- [ ] Project directory accessible: `C:\Users\MMosel\Webshop_Blackbox_Tests`

### Build & Dependencies
- [ ] Project builds successfully: `dotnet build`
- [ ] No build errors or warnings
- [ ] Playwright package restored (version 1.57.0)
- [ ] xUnit package restored (version 2.9.2)

### Playwright Browsers
- [ ] Playwright browsers installed: `pwsh playwright.ps1 install`
- [ ] Chromium browser available
- [ ] (Optional) Firefox browser available
- [ ] (Optional) WebKit browser available

### Application Under Test
- [ ] Webshop application is **running**
- [ ] Accessible at: `http://localhost:5253/webshop.html`
- [ ] Homepage loads successfully in browser
- [ ] No server errors in application logs

### File Permissions
- [ ] Write access to `test-results` directory
- [ ] Write access to `TestResults` directory
- [ ] Sufficient disk space (500MB recommended for screenshots/videos)

## Test Execution Checklist

### Quick Smoke Test
- [ ] Run single test: `dotnet test --filter "Name=Test01_HomePage_ShouldLoad_Successfully"`
- [ ] Test passes or fails gracefully
- [ ] Screenshot generated (check `test-results/screenshots/`)

### Full Test Suite
- [ ] Run all Claude Sonnet 4.5 tests: `dotnet test --filter "Model=Claude_Sonnet-4.5"`
- [ ] Monitor console output for progress
- [ ] No unexpected crashes or hangs
- [ ] Total duration < 15 minutes (adjust based on your environment)

### Category Testing
- [ ] **Exploratory Tests** (15 tests): `dotnet test --filter "Category=Exploratory"`
- [ ] **Accessibility Tests** (15 tests): `dotnet test --filter "Category=Accessibility"`
- [ ] **Shopping Cart Tests** (11 tests): `dotnet test --filter "Category=ShoppingCart"`
- [ ] **Form Validation Tests** (15 tests): `dotnet test --filter "Category=FormValidation"`
- [ ] **Responsive Tests** (15 tests): `dotnet test --filter "Category=Responsive"`

## Post-Execution Checklist

### Test Results Review
- [ ] Check test pass/fail summary
- [ ] Review failed test names
- [ ] Check test duration (identify slow tests)
- [ ] Verify expected test count: **75+ tests**

### Artifacts Review
- [ ] **Screenshots** generated in `test-results/screenshots/`
- [ ] **Traces** captured in `test-results/traces/`
- [ ] **Videos** recorded (if enabled) in `test-results/videos/`
- [ ] **Logs** available in `test-results/logs/`
- [ ] **TRX reports** (if generated) in `TestResults/`

### Failed Tests Analysis
- [ ] Open screenshot for each failed test
- [ ] Review trace file in Playwright trace viewer
- [ ] Check console logs for JavaScript errors
- [ ] Verify HTML snapshot for page state

### Known Issues Check
- [ ] Compare failures against known issues list
- [ ] Document new failures
- [ ] Create bug reports for legitimate failures
- [ ] Update test cases if application changed

## Debugging Checklist (If Tests Fail)

### Basic Debugging
- [ ] Re-run failed test individually
- [ ] Check if failure is consistent
- [ ] Review error message in console
- [ ] Check if webshop is still running

### Advanced Debugging
- [ ] Run test with verbose logging: `--logger "console;verbosity=detailed"`
- [ ] Open Playwright trace: `pwsh playwright.ps1 show-trace [trace-file].zip`
- [ ] Review HTML snapshot at failure point
- [ ] Check network requests in trace
- [ ] Verify element selectors are still valid

### Environment Issues
- [ ] Verify webshop URL is correct
- [ ] Check if port 5253 is available
- [ ] Restart webshop application
- [ ] Clear browser cache (reinstall Playwright browsers)
- [ ] Check antivirus/firewall settings

### Test Code Issues
- [ ] Review recent code changes
- [ ] Check for timing issues (add delays if needed)
- [ ] Verify element selectors match current HTML
- [ ] Update expected values if application changed
- [ ] Check for race conditions in async code

## Reporting Checklist

### Test Report Generation
- [ ] Generate TRX report: `dotnet test --logger "trx"`
- [ ] Generate coverage report (if using coverage tools)
- [ ] Create HTML report using ReportGenerator (optional)
- [ ] Archive test artifacts (screenshots, traces, videos)

### Documentation
- [ ] Update test execution log
- [ ] Document any skipped tests and reasons
- [ ] Record test environment details
- [ ] Note any manual interventions required
- [ ] Update known issues list

### Communication
- [ ] Share test results with team
- [ ] Report critical failures immediately
- [ ] Provide screenshots/traces for failures
- [ ] Document workarounds for known issues
- [ ] Update test status in tracking system

## Maintenance Checklist

### Regular Maintenance (Weekly)
- [ ] Review and update test data
- [ ] Check for flaky tests
- [ ] Update element selectors if needed
- [ ] Review test execution times
- [ ] Clean up old test artifacts

### Periodic Review (Monthly)
- [ ] Review test coverage gaps
- [ ] Add new tests for new features
- [ ] Remove obsolete tests
- [ ] Update documentation
- [ ] Review and refactor test code

### Updates & Upgrades
- [ ] Check for Playwright updates
- [ ] Check for .NET updates
- [ ] Update test dependencies
- [ ] Verify compatibility after updates
- [ ] Update CI/CD pipeline if needed

## CI/CD Integration Checklist

### GitHub Actions Setup
- [ ] Copy `.github-workflows-example.yml` to `.github/workflows/`
- [ ] Configure repository secrets (if needed)
- [ ] Test workflow locally using `act` (optional)
- [ ] Push to repository and verify workflow runs
- [ ] Review workflow artifacts after run

### CI/CD Configuration
- [ ] Configure test triggers (push, PR, schedule)
- [ ] Set up parallel execution across browsers
- [ ] Configure artifact retention period
- [ ] Set up test result reporting
- [ ] Configure failure notifications

## Performance Checklist

### Execution Speed
- [ ] Tests complete in reasonable time (< 15 minutes)
- [ ] No tests timing out
- [ ] Parallel execution working correctly
- [ ] Browser startup not delayed
- [ ] Network requests not blocking

### Resource Usage
- [ ] Memory usage acceptable (< 2GB)
- [ ] CPU usage reasonable
- [ ] Disk space sufficient
- [ ] No resource leaks
- [ ] Browser processes cleaned up properly

## Quality Checklist

### Test Quality
- [ ] Tests are deterministic (same input = same output)
- [ ] No flaky tests (intermittent failures)
- [ ] Tests are independent (can run in any order)
- [ ] Clear assertion messages
- [ ] Appropriate test data used

### Code Quality
- [ ] Code follows C# conventions
- [ ] Page Objects properly structured
- [ ] Helper methods appropriately used
- [ ] Comments where needed
- [ ] No code duplication

## Final Sign-Off

### Test Execution Summary
- **Date**: _______________
- **Executor**: _______________
- **Environment**: _______________
- **Total Tests Run**: _______________
- **Tests Passed**: _______________
- **Tests Failed**: _______________
- **Tests Skipped**: _______________
- **Duration**: _______________
- **Status**: [ ] ✅ Pass [ ] ❌ Fail [ ] ⚠️ With Issues

### Notes
```
_______________________________________________
_______________________________________________
_______________________________________________
_______________________________________________
```

### Approvals
- [ ] Test results reviewed by QA lead
- [ ] Failures documented and tracked
- [ ] Test report published
- [ ] Stakeholders notified

---

**Version**: 1.0
**Last Updated**: January 2026  
**Category**: Claude Sonnet 4.5 (No MCP)
