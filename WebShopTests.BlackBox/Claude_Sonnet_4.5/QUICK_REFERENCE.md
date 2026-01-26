# Quick Reference Guide - Claude Sonnet 4.5 Tests

## 🚀 Quick Start

### 1. Ensure Webshop is Running
```bash
# Webshop must be accessible at:
http://localhost:5253/webshop.html
```

### 2. Navigate to Test Directory
```bash
cd C:\Users\MMosel\Webshop_Blackbox_Tests
```

### 3. Run All Tests
```bash
dotnet test --filter "Model=Claude_Sonnet-4.5"
```

---

## 📊 Test Commands Cheat Sheet

### Run by Category
```bash
# Effectiveness - Can users complete tasks?
dotnet test --filter "Category=Effectiveness"

# Efficiency - How quickly?
dotnet test --filter "Category=Efficiency"

# Error Tolerance - Can they recover?
dotnet test --filter "Category=ErrorTolerance"

# Consistency - Is UI uniform?
dotnet test --filter "Category=Consistency"

# Satisfaction - Good UX?
dotnet test --filter "Category=Satisfaction"

# Exploratory - Edge cases?
dotnet test --filter "Category=Exploratory"

# Accessibility - A11y compliant?
dotnet test --filter "Category=Accessibility"

# Responsive - Works on all devices?
dotnet test --filter "Category=Responsive"
```

### Run by Priority
```bash
# Critical tests only
dotnet test --filter "Priority=Critical"

# High + Critical
dotnet test --filter "Priority=Critical|Priority=High"

# Everything except Low
dotnet test --filter "Priority!=Low"
```

### Run Specific Test Class
```bash
dotnet test --filter "FullyQualifiedName~EffectivenessTests"
dotnet test --filter "FullyQualifiedName~AccessibilityTests"
dotnet test --filter "FullyQualifiedName~ResponsiveTests"
```

### Run Single Test
```bash
dotnet test --filter "FullyQualifiedName~CompleteEcommerceFlow_SearchAddToCart_ShouldSucceed"
```

### Generate Test Report
```bash
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx;LogFileName=claude45_results.trx"
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "html;LogFileName=claude45_results.html"
```

---

## 📁 File Structure

```
Claude_Sonnet_4.5/
├── BaseTest.cs                    # Common utilities & setup
├── EffectivenessTests.cs          # Task completion (8 tests)
├── EfficiencyTests.cs             # Performance (8 tests)
├── ErrorToleranceTests.cs         # Error handling (9 tests)
├── ConsistencyTests.cs            # UI uniformity (8 tests)
├── SatisfactionTests.cs           # UX quality (10 tests)
├── ExploratoryTests.cs            # Edge cases (9 tests)
├── AccessibilityTests.cs          # A11y (10 tests)
├── ResponsiveTests.cs             # Multi-device (10 tests)
├── README.md                      # Full documentation
├── TEST_SUITE_SUMMARY.md          # Overview
├── TEST_REPORT_TEMPLATE.md        # Blank report form
├── QUICK_REFERENCE.md             # This file
└── screenshots/                   # Generated during tests
```

---

## 🎯 Test Categories Explained

| Icon | Category | Count | What it Tests |
|------|----------|-------|---------------|
| ✅ | Effectiveness | 8 | Can users complete their goals? |
| ⚡ | Efficiency | 8 | How fast can they do it? |
| 🛡️ | Error Tolerance | 9 | Can they recover from mistakes? |
| 🔄 | Consistency | 8 | Is the UI predictable? |
| 😊 | Satisfaction | 10 | Is the experience pleasant? |
| 🔍 | Exploratory | 9 | What about edge cases? |
| ♿ | Accessibility | 10 | Can everyone use it? |
| 📱 | Responsive | 10 | Works on all devices? |

**Total:** 72 comprehensive tests

---

## 📸 Screenshot Naming

Pattern: `[Category]_[##]_[Description]_[timestamp].png`

Examples:
```
EffectivenessTest_01_Homepage_20260126_143022.png
EffectivenessTest_02_SearchResults_20260126_143025.png
Accessibility_06_ARIA_20260126_144512.png
Responsive_03_Mobile_375x667_20260126_145033.png
```

Location: `Claude_Sonnet_4.5/screenshots/`

---

## 🔧 Common Troubleshooting

### Webshop Not Running
```
Error: net::ERR_CONNECTION_REFUSED
Solution: Start the webshop at http://localhost:5253/webshop.html
```

### Playwright Not Installed
```
Error: Playwright driver not found
Solution: pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Tests Timing Out
```
Error: Timeout 30000ms exceeded
Solution: Increase timeout in BaseTest.cs or check webshop performance
```

### Screenshots Not Saving
```
Issue: Can't find screenshots
Solution: Check Claude_Sonnet_4.5/screenshots/ folder is created
```

---

## 📈 Performance Benchmarks

| Operation | Target | Good | Acceptable | Poor |
|-----------|--------|------|------------|------|
| Page Load | < 3s | < 1s | 1-3s | > 3s |
| Search | < 1s | < 200ms | 200ms-1s | > 1s |
| Add to Cart | < 3s | < 500ms | 500ms-3s | > 3s |
| Cart Open | < 1s | < 300ms | 300ms-1s | > 1s |

---

## ✅ Test Pass Criteria

### Effectiveness
- ✅ All user journeys complete successfully
- ✅ < 5 steps for common tasks
- ✅ 100% task completion rate

### Efficiency
- ✅ Operations meet performance targets
- ✅ Response time CV < 50%
- ✅ Keyboard shortcuts available

### Error Tolerance
- ✅ No crashes on invalid input
- ✅ Clear error messages
- ✅ Easy recovery paths

### Consistency
- ✅ UI patterns uniform
- ✅ Terminology consistent
- ✅ Same behavior for same actions

### Satisfaction
- ✅ Visual feedback immediate
- ✅ CTAs clear
- ✅ Professional appearance

### Exploratory
- ✅ Back button works
- ✅ Refresh doesn't break
- ✅ Edge cases handled

### Accessibility
- ✅ Keyboard accessible
- ✅ ARIA labels present
- ✅ WCAG 2.1 Level AA

### Responsive
- ✅ Works on 6 device sizes
- ✅ Touch targets ≥ 44x44px
- ✅ No horizontal scroll on mobile

---

## 🐛 Debugging Tips

### View Console Output
Tests print progress to console:
```
✓ Quick add to cart completed in 450ms (1 click)
✓ Added 5 items in 2341ms
✓ Search filtered 31 products in 234ms
```

### Check Screenshots
Every test step is captured:
1. Find failing test name
2. Go to `screenshots/` folder
3. Look for matching screenshot files
4. View sequence to see where it failed

### Run Single Test with Verbose
```bash
dotnet test --filter "FullyQualifiedName~TestName" -v detailed
```

### Enable Video Recording
In BaseTest.cs, videos are already configured:
```csharp
RecordVideoDir = Path.Combine(ScreenshotPath, "..", "videos")
```

---

## 📝 Maintenance

### Update Selectors
If UI changes, update in `BaseTest.cs`:
```csharp
protected async Task AddProductToCart(string productName)
{
    // Update selector here if product card structure changes
    var productCard = Page.Locator($".product-card:has-text('{productName}')").First;
    await productCard.Locator("button:has-text('In den Warenkorb')").ClickAsync();
}
```

### Adjust Performance Targets
If requirements change, update assertions:
```csharp
// Change from 3 seconds to 5 seconds
Assert.True(addTime.TotalSeconds < 5, $"Should take < 5s, took {addTime.TotalSeconds:F2}s");
```

### Add New Test
1. Choose appropriate test file
2. Copy existing test pattern
3. Follow naming convention
4. Add screenshots
5. Update README count

---

## 🎓 Learning Resources

### Playwright C#
- https://playwright.dev/dotnet/docs/intro
- https://playwright.dev/dotnet/docs/api/class-page

### xUnit
- https://xunit.net/docs/getting-started/netfx/visual-studio
- https://xunit.net/docs/comparisons

### WCAG 2.1
- https://www.w3.org/WAI/WCAG21/quickref/

### Usability Heuristics
- Nielsen Norman Group: https://www.nngroup.com/articles/ten-usability-heuristics/

---

## 🏆 Success Metrics

**After running all 72 tests, you should achieve:**

- ✅ 100% test pass rate
- ✅ < 3s average page load
- ✅ < 1s average search response
- ✅ WCAG 2.1 AA compliance
- ✅ Works on all 6 device sizes
- ✅ 0 console errors
- ✅ All user journeys complete
- ✅ Professional UX rating

---

## 🆘 Support

### Test Not Working?
1. Check webshop is running
2. Verify Playwright installed
3. Check .NET 9.0 SDK installed
4. Review test output logs
5. Check screenshots for visual debugging

### Need to Modify Tests?
1. Read inline documentation in test files
2. Check BaseTest.cs for helper methods
3. Follow existing test patterns
4. Update README.md with changes

### Comparing Models?
```bash
# Run all models
dotnet test --filter "Model=Claude_Sonnet-4.5" --logger "trx"
dotnet test --filter "Model=GPT-5" --logger "trx"
dotnet test --filter "Model=Gemini_2.5" --logger "trx"

# Compare results in TestResults/ folder
```

---

**Quick Tip:** Bookmark this file for fast reference! 🔖

**Model:** Claude Sonnet 4.5  
**Version:** 1.0  
**Last Updated:** January 26, 2026
