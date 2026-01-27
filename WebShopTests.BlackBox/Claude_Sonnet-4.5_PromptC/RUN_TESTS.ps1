# PowerShell Test Execution Scripts
# Navigate to project directory before running these commands

# ============================================
# SETUP & INSTALLATION
# ============================================

# Build the project
function Build-Tests {
    Write-Host "Building test project..." -ForegroundColor Cyan
    dotnet build C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\WebShopTests.BlackBox.csproj
}

# Install Playwright browsers
function Install-PlaywrightBrowsers {
    Write-Host "Installing Playwright browsers..." -ForegroundColor Cyan
    $playwrightScript = "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1"
    
    if (Test-Path $playwrightScript) {
        pwsh $playwrightScript install
        Write-Host "Browsers installed successfully!" -ForegroundColor Green
    } else {
        Write-Host "Build the project first using Build-Tests" -ForegroundColor Red
    }
}

# ============================================
# RUN ALL TESTS
# ============================================

# Run all Claude Sonnet 4.5 tests
function Run-AllTests {
    Write-Host "Running all Claude Sonnet 4.5 tests..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "Model=Claude_Sonnet-4.5" `
        --logger "console;verbosity=detailed"
}

# Run tests in headed mode (browser visible)
function Run-AllTests-Headed {
    Write-Host "Running tests with visible browser..." -ForegroundColor Cyan
    $env:HEADED = "1"
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "Model=Claude_Sonnet-4.5" `
        --logger "console;verbosity=detailed"
    Remove-Item Env:\HEADED
}

# ============================================
# RUN INDIVIDUAL TESTS
# ============================================

# Run homepage load test
function Run-HomepageTest {
    Write-Host "Running homepage load test..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~HomePage_Should_Load_Successfully"
}

# Run explorative navigation test
function Run-NavigationTest {
    Write-Host "Running explorative navigation test..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Explore_All_Clickables_Navigate_Application"
}

# Run form testing
function Run-FormTest {
    Write-Host "Running form validation test..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Fill_Forms_With_Valid_And_Invalid_Data"
}

# Run accessibility test
function Run-AccessibilityTest {
    Write-Host "Running accessibility checks..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Accessibility_Checks_ARIA_Labels_Alt_Text"
}

# Run responsive design tests
function Run-ResponsiveTests {
    Write-Host "Running responsive design tests..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Responsive_Design_Different_Viewports"
}

# Run e-commerce flow test
function Run-EcommerceFlowTest {
    Write-Host "Running e-commerce flow test..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Typical_Ecommerce_Flow_AddToCart_And_Checkout"
}

# Run keyboard navigation test
function Run-KeyboardNavTest {
    Write-Host "Running keyboard navigation test..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Keyboard_Navigation_Accessibility"
}

# Run negative testing
function Run-NegativeTests {
    Write-Host "Running negative test scenarios..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Negative_Test_Invalid_Scenarios"
}

# Run performance test
function Run-PerformanceTest {
    Write-Host "Running performance test..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Performance_Page_Load_Time"
}

# Run site discovery test
function Run-SiteDiscoveryTest {
    Write-Host "Running site discovery test..." -ForegroundColor Cyan
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~Discover_All_Pages_Site_Map"
}

# ============================================
# DEBUGGING & DIAGNOSTICS
# ============================================

# Run test with Playwright Inspector (debugging)
function Debug-Test {
    param([string]$TestName)
    
    Write-Host "Starting test with Playwright Inspector..." -ForegroundColor Cyan
    Write-Host "Test: $TestName" -ForegroundColor Yellow
    
    $env:PWDEBUG = "1"
    dotnet test C:\Users\MMosel\Webshop_Blackbox_Tests\Webshop_Blackbox_Tests.sln `
        --filter "FullyQualifiedName~$TestName"
    Remove-Item Env:\PWDEBUG
}

# View trace file
function Show-Trace {
    param([string]$TracePath)
    
    Write-Host "Opening Playwright trace viewer..." -ForegroundColor Cyan
    
    if (-not $TracePath) {
        $TracePath = "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\traces"
        Write-Host "Using default trace path: $TracePath" -ForegroundColor Yellow
    }
    
    playwright show-trace $TracePath
}

# ============================================
# RESULTS & REPORTS
# ============================================

# Open screenshots folder
function Show-Screenshots {
    $screenshotPath = "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\screenshots"
    
    if (Test-Path $screenshotPath) {
        explorer $screenshotPath
        Write-Host "Opening screenshots folder..." -ForegroundColor Green
    } else {
        Write-Host "No screenshots found. Run tests first." -ForegroundColor Yellow
    }
}

# Open videos folder
function Show-Videos {
    $videoPath = "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\videos"
    
    if (Test-Path $videoPath) {
        explorer $videoPath
        Write-Host "Opening videos folder..." -ForegroundColor Green
    } else {
        Write-Host "No videos found. Run tests first." -ForegroundColor Yellow
    }
}

# Open HTML reports folder
function Show-HtmlReports {
    $htmlPath = "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\html"
    
    if (Test-Path $htmlPath) {
        explorer $htmlPath
        Write-Host "Opening HTML reports folder..." -ForegroundColor Green
    } else {
        Write-Host "No HTML reports found. Run tests first." -ForegroundColor Yellow
    }
}

# Clean test results
function Clear-TestResults {
    Write-Host "Cleaning test results..." -ForegroundColor Cyan
    
    $paths = @(
        "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\screenshots",
        "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\videos",
        "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\traces",
        "C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox\bin\Debug\net9.0\test-results\html"
    )
    
    foreach ($path in $paths) {
        if (Test-Path $path) {
            Remove-Item -Path $path -Recurse -Force
            Write-Host "Cleaned: $path" -ForegroundColor Green
        }
    }
    
    Write-Host "Test results cleaned successfully!" -ForegroundColor Green
}

# ============================================
# HELPER FUNCTIONS
# ============================================

# Check if webshop is running
function Test-WebshopRunning {
    Write-Host "Checking if webshop is running..." -ForegroundColor Cyan
    
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5253/webshop.html" -UseBasicParsing -TimeoutSec 5
        
        if ($response.StatusCode -eq 200) {
            Write-Host "✓ Webshop is running on http://localhost:5253" -ForegroundColor Green
            return $true
        }
    } catch {
        Write-Host "✗ Webshop is NOT running on http://localhost:5253" -ForegroundColor Red
        Write-Host "Please start the webshop before running tests." -ForegroundColor Yellow
        return $false
    }
}

# Show available commands
function Show-Commands {
    Write-Host "`n=== Claude Sonnet 4.5 Test Commands ===" -ForegroundColor Cyan
    Write-Host "`nSETUP:" -ForegroundColor Yellow
    Write-Host "  Build-Tests                    - Build the test project"
    Write-Host "  Install-PlaywrightBrowsers     - Install Playwright browsers"
    Write-Host "  Test-WebshopRunning            - Check if webshop is running"
    
    Write-Host "`nRUN ALL TESTS:" -ForegroundColor Yellow
    Write-Host "  Run-AllTests                   - Run all tests"
    Write-Host "  Run-AllTests-Headed            - Run with visible browser"
    
    Write-Host "`nRUN INDIVIDUAL TESTS:" -ForegroundColor Yellow
    Write-Host "  Run-HomepageTest               - Homepage load test"
    Write-Host "  Run-NavigationTest             - Explorative navigation"
    Write-Host "  Run-FormTest                   - Form validation"
    Write-Host "  Run-AccessibilityTest          - Accessibility checks"
    Write-Host "  Run-ResponsiveTests            - Responsive design"
    Write-Host "  Run-EcommerceFlowTest          - E-commerce flow"
    Write-Host "  Run-KeyboardNavTest            - Keyboard navigation"
    Write-Host "  Run-NegativeTests              - Negative scenarios"
    Write-Host "  Run-PerformanceTest            - Performance metrics"
    Write-Host "  Run-SiteDiscoveryTest          - Site discovery"
    
    Write-Host "`nDEBUGGING:" -ForegroundColor Yellow
    Write-Host "  Debug-Test 'TestName'          - Run test with Playwright Inspector"
    Write-Host "  Show-Trace 'path/to/trace'     - View Playwright trace"
    
    Write-Host "`nRESULTS:" -ForegroundColor Yellow
    Write-Host "  Show-Screenshots               - Open screenshots folder"
    Write-Host "  Show-Videos                    - Open videos folder"
    Write-Host "  Show-HtmlReports               - Open HTML reports"
    Write-Host "  Clear-TestResults              - Clean all test results"
    
    Write-Host "`nHELP:" -ForegroundColor Yellow
    Write-Host "  Show-Commands                  - Show this help"
    Write-Host ""
}

# ============================================
# AUTO-EXECUTE
# ============================================

# Show commands on load
Show-Commands

# Check if webshop is running
Write-Host "`nQuick Check:" -ForegroundColor Cyan
Test-WebshopRunning

Write-Host "`nTo get started, run: Build-Tests" -ForegroundColor Green
Write-Host ""
