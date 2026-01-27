# Quick Start Guide - WebShop E2E Tests

## 🚀 Quick Start (5 Minutes)

### Step 1: Ensure WebShop is Running
```powershell
# Your webshop should be running at:
# http://localhost:5253/webshop.html
```

### Step 2: Install Playwright Browsers
```powershell
cd C:\Users\MMosel\Webshop_Blackbox_Tests\WebShopTests.BlackBox
dotnet build
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Step 3: Run Tests
```powershell
# Run all Claude Sonnet 4.5 tests
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

## 📊 View Results

### Screenshots
```powershell
# Open screenshots folder
explorer bin\Debug\net9.0\test-results\screenshots
```

### HTML Reports
```powershell
# Open HTML reports
explorer bin\Debug\net9.0\test-results\html
```

## 🎯 Common Commands

### Run Individual Tests
```powershell
# Homepage test
dotnet test --filter "FullyQualifiedName~HomePage_Should_Load_Successfully"

# Navigation test
dotnet test --filter "FullyQualifiedName~Explore_All_Clickables"

# Accessibility test
dotnet test --filter "FullyQualifiedName~Accessibility_Checks"

# E-commerce flow
dotnet test --filter "FullyQualifiedName~Typical_Ecommerce_Flow"

# Form testing
dotnet test --filter "FullyQualifiedName~Fill_Forms_With_Valid_And_Invalid_Data"

# Responsive design
dotnet test --filter "FullyQualifiedName~Responsive_Design"
```

### Run with Browser Visible
```powershell
# Edit appsettings.json and set "Headless": false
# Then run:
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

### Run with Verbose Output
```powershell
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "console;verbosity=detailed"
```

## 🔍 What Gets Tested?

✅ Homepage loads correctly  
✅ All interactive elements work  
✅ Forms validate input correctly  
✅ Accessibility standards met  
✅ Responsive across devices  
✅ E-commerce purchase flow  
✅ Keyboard navigation  
✅ Error handling  
✅ Performance metrics  
✅ Complete site mapping  

## 🐛 Debugging

### View Playwright Inspector
```powershell
$env:PWDEBUG="1"
dotnet test --filter "FullyQualifiedName~YourTestName"
```

### View Trace Files
```powershell
playwright show-trace bin\Debug\net9.0\test-results\traces\trace.zip
```

## 📁 Output Locations

| Type | Location |
|------|----------|
| Screenshots | `bin/Debug/net9.0/test-results/screenshots/` |
| Videos | `bin/Debug/net9.0/test-results/videos/` |
| Traces | `bin/Debug/net9.0/test-results/traces/` |
| HTML Reports | `bin/Debug/net9.0/test-results/html/` |

## ⚙️ Configuration

Edit these files to customize:

- `appsettings.json` - Playwright settings (headless mode, timeouts)
- `Configuration/TestConfiguration.cs` - Test URLs, timeouts, directories
- `Configuration/TestDataGenerator.cs` - Test data values

## 🆘 Troubleshooting

### "Browser not found"
```powershell
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### "Connection refused"
Check if webshop is running at http://localhost:5253

### Tests timeout
Increase timeout in `TestConfiguration.cs`

## 📚 Full Documentation

See [README.md](README.md) for complete documentation.

---

**Model**: Claude Sonnet 4.5  
**Category**: `Claude_Sonnet-4.5`
