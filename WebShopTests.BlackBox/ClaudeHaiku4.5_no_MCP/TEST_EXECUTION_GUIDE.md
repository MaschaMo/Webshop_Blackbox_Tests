# Test Execution Guide

## Quick Start

### Prerequisites
1. **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download)
2. **Webshop Application** - Running at `http://localhost:5253/webshop.html`
3. **Git/GitHub** (optional) - For version control
4. **Visual Studio Code** or **Visual Studio 2022** (optional)

### Verify Prerequisites
```bash
# Check .NET version
dotnet --version

# Test application connectivity
curl http://localhost:5253/webshop.html

# Navigate to project directory
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox
```

---

## Installation

### 1. Restore NuGet Packages
```bash
dotnet restore
```

**Expected Output:**
```
Determining projects to restore...
Restored C:\Users\MMosel\...\WebShopTests.BlackBox.csproj (in 2.34 sec).
```

### 2. Install Playwright Browsers
```bash
# Automatic (on first test run)
dotnet test

# Or manual installation
pwsh bin/Debug/net9.0/playwright.ps1 install
```

---

## Running Tests

### Basic Commands

#### Run All Tests
```bash
dotnet test
```

#### Run with Detailed Output
```bash
dotnet test --logger "console;verbosity=detailed"
```

#### Run Specific Test Category
```bash
# Navigation tests only
dotnet test --filter "Category=Navigation"

# Form handling tests
dotnet test --filter "Category=FormHandling"

# Accessibility tests
dotnet test --filter "Category=Accessibility"

# Responsive design tests
dotnet test --filter "Category=ResponsiveDesign"

# Error handling tests
dotnet test --filter "Category=ErrorHandling"

# Performance tests
dotnet test --filter "Category=Performance"

# Content validation tests
dotnet test --filter "Category=ContentValidation"

# Element discovery tests
dotnet test --filter "Category=ElementDiscovery"
```

#### Run Tests for Specific AI Model
```bash
# Claude Haiku 4.5 tests
dotnet test --filter "Model=Claude_Haiku-4.5"

# Claude Sonnet 4 tests
dotnet test --filter "Model=Claude_Sonnet-4"

# Claude Sonnet 4.5 tests
dotnet test --filter "Model=Claude_Sonnet-4.5"

# GPT-4.1 tests
dotnet test --filter "Model=GPT-4.1"

# GPT-5 tests
dotnet test --filter "Model=GPT-5"

# Grok Code Fast 1 tests
dotnet test --filter "Model=Grok_Code_Fast_1"

# Gemini 2.5 tests
dotnet test --filter "Model=Gemini_2.5"
```

#### Combine Filters
```bash
# Navigation tests for Claude Haiku 4.5 only
dotnet test --filter "Category=Navigation&Model=Claude_Haiku-4.5"

# All tests except Error Handling
dotnet test --filter "Category!=ErrorHandling"

# Form or Accessibility tests
dotnet test --filter "Category=FormHandling|Category=Accessibility"
```

#### Run in Headed Mode (see browser)
```bash
# Edit file first to set Headless = false
# Then run tests
dotnet test --filter "Category=Navigation"
```

#### Run with Custom Timeout
```bash
# 15 minute timeout
dotnet test --test-adapter-path:. -- RunConfiguration.TestSessionTimeout=900000
```

---

## Test Filtering Reference

### Categories
```
Navigation
ElementDiscovery
FormHandling
ResponsiveDesign
Accessibility
ErrorHandling
Performance
ContentValidation
```

### Models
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
# Single value
dotnet test --filter "Category=Navigation"

# Multiple values (OR)
dotnet test --filter "Category=Navigation|Category=FormHandling"

# Combine conditions (AND)
dotnet test --filter "Category=Navigation&Model=Claude_Haiku-4.5"

# Exclude (NOT)
dotnet test --filter "Category!=ErrorHandling"

# Complex filter
dotnet test --filter "(Category=FormHandling|Category=ElementDiscovery)&Model=Claude_Haiku-4.5"
```

---

## Output & Results

### Console Output
```bash
dotnet test --logger "console;verbosity=detailed"
```

**Example Output:**
```
Test Run Successful.

Total tests: 16
Passed: 14
Failed: 1
Skipped: 1
Total time: 42.345 seconds
```

### Test Results Files

Tests generate artifacts in: `bin/Debug/net9.0/test-failures/`

#### Screenshots
```
bin/Debug/net9.0/test-failures/screenshots/
├── Responsive_1920x1080_20260120_151638.png
├── Responsive_768x1024_20260120_151640.png
├── Responsive_375x667_20260120_151642.png
├── Explore_All_Clickables_Navigate_Application_failure-20260120_151638.png
└── Fill_Forms_With_Valid_And_Invalid_Data_failure-20260120_151650.png
```

#### Videos
```
bin/Debug/net9.0/test-failures/videos/
├── Responsive_Design_Multiple_Viewports-20260120_151638.webm
├── Typical_Ecommerce_Flow_AddToCart_And_Checkout-20260120_151957.webm
└── Explore_All_Clickables_Navigate_Application-20260120_152028.webm
```

#### Traces
```
bin/Debug/net9.0/test-failures/traces/
├── Explore_All_Clickables_Navigate_Application_20260120_151613.zip
├── Fill_Forms_With_Valid_And_Invalid_Data_20260120_152027.zip
├── Typical_Ecommerce_Flow_AddToCart_And_Checkout_20260120_151957.zip
└── Responsive_Design_Multiple_Viewports_20260120_152028.zip
```

### View Playwright Traces
```bash
# Install trace viewer (one-time)
npm install -g @playwright/test

# View trace
npx playwright show-trace "bin/Debug/net9.0/test-failures/traces/trace-file.zip"
```

---

## Continuous Integration

### GitHub Actions

Create `.github/workflows/tests.yml`:
```yaml
name: Webshop UI Tests

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main]

jobs:
  test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '9.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Run tests
      run: dotnet test --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=detailed"
    
    - name: Upload test results
      if: always()
      uses: actions/upload-artifact@v3
      with:
        name: test-results
        path: |
          **/test-results.trx
          bin/Debug/net9.0/test-failures/

    - name: Publish test results
      if: always()
      uses: EnricoMi/publish-unit-test-result-action@v2
      with:
        files: '**/test-results.trx'
```

### Azure DevOps

Create `azure-pipelines.yml`:
```yaml
trigger:
  - main
  - develop

pr:
  - main

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Debug'

steps:
- task: UseDotNet@2
  inputs:
    version: '9.0.x'
  displayName: 'Install .NET 9.0'

- task: DotNetCoreCLI@2
  inputs:
    command: 'restore'
  displayName: 'Restore NuGet packages'

- task: DotNetCoreCLI@2
  inputs:
    command: 'test'
    arguments: '--configuration $(buildConfiguration) --logger "trx;LogFileName=test-results.trx" --logger "console;verbosity=detailed"'
  displayName: 'Run tests'

- task: PublishTestResults@2
  condition: always()
  inputs:
    testResultsFormat: 'VSTest'
    testResultsFiles: '**/test-results.trx'
  displayName: 'Publish test results'

- task: PublishBuildArtifacts@1
  condition: always()
  inputs:
    PathtoPublish: 'bin/Debug/net9.0/test-failures/'
    ArtifactName: 'test-artifacts'
  displayName: 'Upload test artifacts'
```

### Run in CI/CD
```bash
# Docker example
docker run --rm -v $(pwd):/app mcr.microsoft.com/dotnet/sdk:9.0 bash -c "cd /app && dotnet test"
```

---

## Debugging & Troubleshooting

### Enable Debugging

#### Headed Mode (See Browser)
Edit `WebShopExploratoryTests.cs`:
```csharp
_browser = await playwright.Chromium.LaunchAsync(new() { 
    Headless = false  // Change to false
});
```

Then run:
```bash
dotnet test --filter "Category=Navigation"
```

#### Verbose Logging
```bash
dotnet test --logger "console;verbosity=detailed"
```

#### Save Traces for Failed Tests
Traces are automatically saved for failed tests in:
```
bin/Debug/net9.0/test-failures/traces/
```

View with:
```bash
npx playwright show-trace <trace-file>.zip
```

### Common Issues

#### Issue: "Application not running"
```
PlaywrightException: Failed to navigate to http://localhost:5253/webshop.html
```

**Solution:**
```bash
# Verify application is running
curl http://localhost:5253/webshop.html

# Start application (varies by app type)
# Example for .NET app:
dotnet run --project <app-project>
```

#### Issue: "Element not found"
```
PlaywrightException: Timeout 5000ms exceeded waiting for locator
```

**Solution:**
- Check if page structure matches test selectors
- Increase timeout: `await locator.WaitForAsync(..., new LocatorWaitForOptions { Timeout = 10000 })`
- Use more flexible selectors: `_page.Locator("button:has-text('Click')")`

#### Issue: "Permission denied" (video/screenshot)
```
UnauthorizedAccessException: Access to path denied
```

**Solution:**
```bash
# Create directories manually
mkdir -p bin/Debug/net9.0/test-failures/{screenshots,videos,traces}

# Fix permissions
chmod 755 bin/Debug/net9.0/test-failures/*
```

#### Issue: "Playwright browsers not installed"
```
PlaywrightException: Executable doesn't exist at
```

**Solution:**
```bash
# Install Playwright browsers
pwsh bin/Debug/net9.0/playwright.ps1 install
```

---

## Performance Testing

### Measure Individual Test Time
```bash
dotnet test --logger "console;verbosity=detailed" | grep -E "Test|passed|failed|time"
```

### Run Load Test (Multiple Iterations)
Create a loop script:
```bash
#!/bin/bash
for i in {1..5}; do
  echo "Run $i"
  dotnet test --filter "Category=Navigation"
done
```

### Profiling
```bash
# Time entire test suite
time dotnet test

# Measure single test
time dotnet test --filter "FullyQualifiedName~Navigate_HomePage_Should_Load_Successfully"
```

---

## Generating Reports

### TRX (Visual Studio Test Results)
```bash
dotnet test --logger "trx;LogFileName=test-results.trx"
```

View in Visual Studio or with:
```bash
# Windows
start test-results.trx

# Linux/Mac
open test-results.trx
```

### JUnit Format (CI/CD Compatible)
```bash
dotnet test --logger "junit;LogFileName=test-results.xml"
```

### Console Summary
```bash
dotnet test --logger "console;verbosity=minimal"
```

---

## Comparative Testing (Multiple AI Models)

### Run Tests for Single Model
```bash
# Test Claude Haiku 4.5
dotnet test --filter "Model=Claude_Haiku-4.5" > claude-haiku-45.log

# Test Claude Sonnet 4
dotnet test --filter "Model=Claude_Sonnet-4" > claude-sonnet-4.log

# Test GPT-4.1
dotnet test --filter "Model=GPT-4.1" > gpt-41.log
```

### Compare Results
```bash
# Create comparison report
echo "=== Test Results Comparison ===" > comparison.txt
echo "Claude Haiku 4.5:" >> comparison.txt
grep -E "passed|failed" claude-haiku-45.log >> comparison.txt
echo "Claude Sonnet 4:" >> comparison.txt
grep -E "passed|failed" claude-sonnet-4.log >> comparison.txt
echo "GPT-4.1:" >> comparison.txt
grep -E "passed|failed" gpt-41.log >> comparison.txt
```

### Batch Testing Script
```powershell
# PowerShell script for Windows
$models = @("Claude_Haiku-4.5", "Claude_Sonnet-4", "GPT-4.1")

foreach ($model in $models) {
    Write-Host "Testing $model..."
    dotnet test --filter "Model=$model" `
        --logger "trx;LogFileName=results-$model.trx"
}

Write-Host "All tests complete. Check results-*.trx files"
```

---

## Cleanup

### Clear Test Artifacts
```bash
# Remove all test output
rm -r bin/Debug/net9.0/test-failures/

# Remove build artifacts
rm -r bin/ obj/

# Full clean
dotnet clean
```

### Clean Specific Artifact Type
```bash
# Remove only videos (save space)
rm -r bin/Debug/net9.0/test-failures/videos/

# Remove only screenshots
rm -r bin/Debug/net9.0/test-failures/screenshots/

# Keep only traces
rm -r bin/Debug/net9.0/test-failures/{videos,screenshots}/
```

---

## Advanced Options

### Custom Test Configuration
Edit `xunit.runner.visualstudio.json`:
```json
{
  "diagnosticMessages": true,
  "parallelizeAssembly": true,
  "parallelizeTestCollections": false,
  "longRunningTestSeconds": 10,
  "shadowCopy": false
}
```

### Environment Variables
```bash
# Linux/Mac
export PLAYWRIGHT_BROWSERS_PATH=/custom/path
dotnet test

# Windows PowerShell
$env:PLAYWRIGHT_BROWSERS_PATH="/custom/path"
dotnet test
```

### Run Specific Test by Name
```bash
dotnet test --filter "FullyQualifiedName~WebShopExploratoryTests.Navigate_HomePage_Should_Load_Successfully"
```

---

## Next Steps

1. ✓ Review [README.md](README.md) for detailed documentation
2. ✓ Run basic tests: `dotnet test --filter "Category=Navigation"`
3. ✓ Check artifacts in `bin/Debug/net9.0/test-failures/`
4. ✓ Extend tests for your specific use cases
5. ✓ Integrate with CI/CD pipeline
6. ✓ Run comparative tests across AI models

---

**Quick Reference Card:**

```bash
# Most Common Commands
dotnet restore                    # Restore packages
dotnet test                       # Run all tests
dotnet test --filter "Category=Navigation"  # Run by category
dotnet test --filter "Model=Claude_Haiku-4.5"  # Run by model
dotnet clean                      # Clean build artifacts
```

---

**Last Updated:** January 27, 2026
