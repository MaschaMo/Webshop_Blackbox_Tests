# Webshop Black Box Test Suite - Test Execution Script
# Claude Sonnet 4.5 Implementation
# Created: January 2026

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet("All", "HomePage", "Authentication", "Cart", "Checkout", "Workflows", "Accessibility")]
    [string]$Category = "All",
    
    [Parameter(Mandatory=$false)]
    [switch]$Verbose,
    
    [Parameter(Mandatory=$false)]
    [switch]$GenerateReport,
    
    [Parameter(Mandatory=$false)]
    [switch]$Parallel,
    
    [Parameter(Mandatory=$false)]
    [string]$OutputPath = "TestResults"
)

# Color output functions
function Write-ColorOutput {
    param(
        [string]$Message,
        [string]$Color = "White"
    )
    Write-Host $Message -ForegroundColor $Color
}

# Banner
Write-Host ""
Write-ColorOutput "╔══════════════════════════════════════════════════════════════╗" "Cyan"
Write-ColorOutput "║      Webshop Black Box Test Suite - Claude Sonnet 4.5       ║" "Cyan"
Write-ColorOutput "║              KNMR Bachelor Thesis Test Project              ║" "Cyan"
Write-ColorOutput "╚══════════════════════════════════════════════════════════════╝" "Cyan"
Write-Host ""

# Check prerequisites
Write-ColorOutput "Checking prerequisites..." "Yellow"

# Check .NET SDK
$dotnetVersion = dotnet --version 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-ColorOutput "❌ .NET SDK not found. Please install .NET 9.0 or higher." "Red"
    exit 1
}
Write-ColorOutput "✅ .NET SDK version: $dotnetVersion" "Green"

# Check if webshop is running
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5253/webshop.html" -Method Head -TimeoutSec 5 -ErrorAction Stop
    Write-ColorOutput "✅ Webshop service is running on http://localhost:5253" "Green"
} catch {
    Write-ColorOutput "⚠️  Warning: Webshop service might not be running on http://localhost:5253" "Yellow"
    Write-ColorOutput "   Tests may fail if the service is not accessible." "Yellow"
    $continue = Read-Host "   Continue anyway? (y/n)"
    if ($continue -ne "y") {
        exit 0
    }
}

Write-Host ""

# Build test filter based on category
$filter = "Model=Claude_Sonnet-4.5"
$testCount = 0

switch ($Category) {
    "HomePage" {
        $filter += "&Page=HomePage"
        $testCount = 19
        Write-ColorOutput "🏠 Running Homepage Tests ($testCount tests)..." "Cyan"
    }
    "Authentication" {
        $filter += "&Page=LoginPage"
        $testCount = 16
        Write-ColorOutput "🔐 Running Authentication Tests ($testCount tests)..." "Cyan"
    }
    "Cart" {
        $filter += "&Page=CartPage"
        $testCount = 20
        Write-ColorOutput "🛒 Running Shopping Cart Tests ($testCount tests)..." "Cyan"
    }
    "Checkout" {
        $filter += "&Page=CheckoutPage"
        $testCount = 19
        Write-ColorOutput "💳 Running Checkout Tests ($testCount tests)..." "Cyan"
    }
    "Workflows" {
        $filter += "&Type=Integration"
        $testCount = 8
        Write-ColorOutput "🔄 Running End-to-End Workflow Tests ($testCount tests)..." "Cyan"
    }
    "Accessibility" {
        $filter += "&Category=Accessibility"
        $testCount = 22
        Write-ColorOutput "♿ Running Accessibility Tests ($testCount tests)..." "Cyan"
    }
    "All" {
        $testCount = 104
        Write-ColorOutput "🚀 Running All Tests ($testCount tests)..." "Cyan"
    }
}

Write-Host ""

# Build command
$command = "dotnet test --filter `"$filter`""

if ($Verbose) {
    $command += " --logger `"console;verbosity=detailed`""
}

if ($Parallel) {
    $command += " --parallel"
    Write-ColorOutput "⚡ Parallel execution enabled" "Yellow"
}

# Create output directory
if (-not (Test-Path $OutputPath)) {
    New-Item -ItemType Directory -Path $OutputPath | Out-Null
}

if ($GenerateReport) {
    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    $reportPath = Join-Path $OutputPath "TestResults_$Category_$timestamp.trx"
    $command += " --logger `"trx;LogFileName=$reportPath`""
    Write-ColorOutput "📊 Test report will be saved to: $reportPath" "Yellow"
}

Write-Host ""
Write-ColorOutput "Executing tests..." "Green"
Write-ColorOutput "Command: $command" "Gray"
Write-Host ""
Write-Host "═══════════════════════════════════════════════════════════════" -ForegroundColor DarkGray

# Execute tests
$startTime = Get-Date
Invoke-Expression $command
$exitCode = $LASTEXITCODE
$endTime = Get-Date
$duration = $endTime - $startTime

Write-Host "═══════════════════════════════════════════════════════════════" -ForegroundColor DarkGray
Write-Host ""

# Summary
if ($exitCode -eq 0) {
    Write-ColorOutput "✅ All tests passed!" "Green"
} else {
    Write-ColorOutput "❌ Some tests failed. Check output above for details." "Red"
}

Write-Host ""
Write-ColorOutput "Execution Summary:" "Cyan"
Write-Host "  Category: $Category"
Write-Host "  Expected Tests: $testCount"
Write-Host "  Duration: $($duration.TotalSeconds.ToString('F2')) seconds"
Write-Host "  Exit Code: $exitCode"

if ($GenerateReport) {
    Write-Host ""
    Write-ColorOutput "📄 Test report generated: $reportPath" "Green"
}

# Show video/screenshot info
Write-Host ""
Write-ColorOutput "Test Artifacts:" "Yellow"
Write-Host "  Videos: ./videos/"
Write-Host "  Screenshots: ./test-results/"

Write-Host ""
Write-ColorOutput "╔══════════════════════════════════════════════════════════════╗" "Cyan"
Write-ColorOutput "║                      Test Run Complete                       ║" "Cyan"
Write-ColorOutput "╚══════════════════════════════════════════════════════════════╝" "Cyan"
Write-Host ""

exit $exitCode
