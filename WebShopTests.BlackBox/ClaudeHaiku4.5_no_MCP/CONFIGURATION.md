# Configuration Guide

## Overview

This guide explains how to configure the Webshop Black-Box Test Suite for different environments, application URLs, and test scenarios.

---

## Environment Configuration

### Base URL Configuration

#### Default Configuration
The default base URL is set in [Pages/BasePage.cs](Pages/BasePage.cs):

```csharp
protected readonly string BaseUrl = "http://localhost:5253/webshop.html";
```

#### Change Base URL
To test a different application instance:

```csharp
// In BasePage.cs
protected readonly string BaseUrl = "http://your-app-url:port/webshop.html";
```

Or via environment variable (advanced):
```csharp
protected readonly string BaseUrl = 
    Environment.GetEnvironmentVariable("WEBSHOP_URL") 
    ?? "http://localhost:5253/webshop.html";
```

### Environment-Specific URLs

Create different configurations for different environments:

```csharp
private string GetBaseUrl(string environment)
{
    return environment switch
    {
        "Development" => "http://localhost:5253/webshop.html",
        "Staging" => "http://staging.example.com/webshop.html",
        "Production" => "https://app.example.com/webshop.html",
        _ => "http://localhost:5253/webshop.html"
    };
}
```

---

## Browser Configuration

### Headless Mode

#### Headless Mode (CI/CD, Automated)
Default - no browser window displayed:

```csharp
_browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
```

#### Headed Mode (Debugging)
Display browser during test execution:

```csharp
_browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
```

### Browser Type Selection

#### Chromium (Default)
```csharp
var browser = await playwright.Chromium.LaunchAsync();
```

#### Firefox
```csharp
var browser = await playwright.Firefox.LaunchAsync();
```

#### WebKit (Safari)
```csharp
var browser = await playwright.Webkit.LaunchAsync();
```

### Multiple Browser Testing

```csharp
[Theory]
[InlineData("chromium")]
[InlineData("firefox")]
[InlineData("webkit")]
public async Task Test_On_Multiple_Browsers(string browserType)
{
    var playwright = await Playwright.CreateAsync();
    var browser = browserType switch
    {
        "chromium" => await playwright.Chromium.LaunchAsync(),
        "firefox" => await playwright.Firefox.LaunchAsync(),
        "webkit" => await playwright.Webkit.LaunchAsync(),
        _ => throw new ArgumentException()
    };
    
    // Test code
    await browser.CloseAsync();
}
```

---

## Viewport & Resolution Configuration

### Predefined Viewports

```csharp
// Desktop (1920x1080)
await _page.SetViewportSizeAsync(1920, 1080);

// Laptop (1366x768)
await _page.SetViewportSizeAsync(1366, 768);

// Tablet (768x1024)
await _page.SetViewportSizeAsync(768, 1024);

// iPad (1024x1366)
await _page.SetViewportSizeAsync(1024, 1366);

// Mobile (375x667)
await _page.SetViewportSizeAsync(375, 667);

// Mobile Large (411x823)
await _page.SetViewportSizeAsync(411, 823);

// Mobile XL (480x854)
await _page.SetViewportSizeAsync(480, 854);
```

### Custom Viewport Configuration

Add to test parameters:

```csharp
[Theory]
[InlineData(1920, 1080, "Desktop")]
[InlineData(768, 1024, "Tablet")]
[InlineData(375, 667, "Mobile")]
[InlineData(1024, 768, "iPad")]
public async Task Responsive_Test(int width, int height, string device)
{
    await _page.SetViewportSizeAsync(width, height);
    // Test code
}
```

---

## Timeout Configuration

### Global Timeout Settings

#### Playwright Default
```csharp
// Default: 30 seconds for all operations
var defaultTimeout = 30000; // milliseconds
```

#### Set Navigation Timeout
```csharp
_page.Context.SetDefaultNavigationTimeoutAsync(5000); // 5 seconds
```

#### Set Action Timeout
```csharp
_page.Context.SetDefaultTimeoutAsync(10000); // 10 seconds
```

### Per-Operation Timeout

#### Wait for Element with Timeout
```csharp
await _page.Locator(".element").WaitForAsync(
    new LocatorWaitForOptions 
    { 
        Timeout = 10000, // 10 seconds
        State = WaitForSelectorState.Visible 
    });
```

#### Click with Timeout
```csharp
await element.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
```

#### Fill with Timeout
```csharp
await element.FillAsync("value", new LocatorFillOptions { Timeout = 3000 });
```

### Timeout Configuration in Base Class

Add to `BasePage.cs`:

```csharp
private readonly int _defaultTimeout = 5000;
private readonly int _navigationTimeout = 10000;

public BasePage(IPage page)
{
    Page = page ?? throw new ArgumentNullException(nameof(page));
    Page.Context.SetDefaultTimeoutAsync(_defaultTimeout);
    Page.Context.SetDefaultNavigationTimeoutAsync(_navigationTimeout);
}
```

---

## Video Recording Configuration

### Video Directory
```csharp
_context = await _browser.NewContextAsync(new BrowserNewContextOptions
{
    RecordVideoDir = Path.Combine(_testOutputPath, "videos"),
    RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 }
});
```

### Change Video Size
```csharp
RecordVideoSize = new RecordVideoSize { Width = 1280, Height = 720 }
```

### Disable Video Recording
```csharp
// Remove RecordVideoDir parameter
_context = await _browser.NewContextAsync();
```

---

## Screenshot Configuration

### Automatic Screenshots on Failure

Add to test teardown:

```csharp
public async Task DisposeAsync()
{
    try
    {
        // Test code
    }
    catch (Exception)
    {
        await _basePage.TakeScreenshotAsync("test_failure");
        throw;
    }
}
```

### Full Page Screenshots
```csharp
await _page.ScreenshotAsync(new PageScreenshotOptions 
{ 
    Path = "screenshot.png",
    FullPage = true  // Capture entire page height
});
```

### Screenshot with Clip
```csharp
await _page.ScreenshotAsync(new PageScreenshotOptions 
{ 
    Path = "screenshot.png",
    Clip = new Clip { X = 0, Y = 0, Width = 800, Height = 600 }
});
```

---

## Network & Performance Configuration

### Network Throttling

```csharp
// Simulate slow 3G
await _page.RouteAsync("**/*", async route =>
{
    await Task.Delay(100); // Add 100ms delay
    await route.ContinueAsync();
});
```

### Custom Network Conditions

```csharp
[Theory]
[InlineData("fast")]
[InlineData("slow")]
[InlineData("offline")]
public async Task Test_Network_Condition(string condition)
{
    await _page.Context.SetNetworkIdleTimeoutAsync(
        condition switch
        {
            "fast" => 1000,
            "slow" => 5000,
            "offline" => 0,
            _ => 3000
        });
    
    // Test code
}
```

### Intercept Network Requests

```csharp
await _page.RouteAsync("**/*.png", async route =>
{
    await route.AbortAsync(); // Block images
});

await _basePage.NavigateAsync();
// Page loads without images
```

---

## Proxy Configuration

```csharp
_browser = await playwright.Chromium.LaunchAsync(new()
{
    Proxy = new Proxy
    {
        Server = "http://proxy-server:3128",
        Username = "username",
        Password = "password"
    }
});
```

---

## Authentication Configuration

### Basic Authentication

```csharp
_context = await _browser.NewContextAsync(new BrowserNewContextOptions
{
    HttpCredentials = new HttpCredentials
    {
        Username = "user",
        Password = "password"
    }
});
```

### Cookie/Token Authentication

```csharp
await _context.AddCookiesAsync(new[] 
{
    new Cookie
    {
        Name = "sessionId",
        Value = "your-session-id",
        Url = "http://localhost:5253"
    }
});
```

### Custom Headers

```csharp
await _context.SetExtraHTTPHeadersAsync(new Dictionary<string, string>
{
    { "Authorization", "Bearer your-token" },
    { "Custom-Header", "value" }
});
```

---

## Test Filtering Configuration

### Create Custom Test Categories

Add to [TestCategories.cs](../../TestCategories.cs):

```csharp
public static class TestCategories
{
    // By Model
    public const string ClaudeHaiku45 = "Claude_Haiku-4.5";
    
    // By Feature
    public const string CriticalPath = "CriticalPath";
    public const string LowPriority = "LowPriority";
    
    // By Environment
    public const string SmokeTests = "SmokeTests";
    public const string RegressionTests = "RegressionTests";
}
```

### Use Custom Categories in Tests

```csharp
[Fact]
[Trait("Category", "CriticalPath")]
[Trait("Priority", "High")]
[Trait("Model", TestCategories.ClaudeHaiku45)]
public async Task Critical_Navigation_Test()
{
    // Test code
}
```

### Run Tests by Custom Category

```bash
# Run critical path tests only
dotnet test --filter "Category=CriticalPath"

# Run high priority tests
dotnet test --filter "Priority=High"

# Run critical path tests for specific model
dotnet test --filter "Category=CriticalPath&Model=Claude_Haiku-4.5"
```

---

## Output Directory Configuration

### Change Output Paths

In `WebShopExploratoryTests.cs`:

```csharp
private readonly string _testOutputPath = 
    Path.Combine(AppContext.BaseDirectory, "test-failures");

private readonly string _videoDir = 
    Path.Combine(_testOutputPath, "videos");

private readonly string _screenshotDir = 
    Path.Combine(_testOutputPath, "screenshots");

private readonly string _traceDir = 
    Path.Combine(_testOutputPath, "traces");
```

### Centralized Configuration

Create `TestConfig.cs`:

```csharp
public static class TestConfig
{
    public static string BaseUrl => 
        Environment.GetEnvironmentVariable("WEBSHOP_URL") 
        ?? "http://localhost:5253/webshop.html";

    public static string OutputPath => 
        Environment.GetEnvironmentVariable("TEST_OUTPUT_PATH") 
        ?? Path.Combine(AppContext.BaseDirectory, "test-failures");

    public static int DefaultTimeout => 
        int.TryParse(Environment.GetEnvironmentVariable("TEST_TIMEOUT"), 
            out int timeout) ? timeout : 5000;

    public static bool IsHeadless => 
        bool.TryParse(Environment.GetEnvironmentVariable("HEADLESS"), 
            out bool headless) ? headless : true;
}
```

Use in tests:

```csharp
private readonly string _baseUrl = TestConfig.BaseUrl;
private readonly int _timeout = TestConfig.DefaultTimeout;
```

---

## CI/CD Configuration

### Environment Variables for CI

Create `.env` file (don't commit):

```env
WEBSHOP_URL=http://localhost:5253/webshop.html
TEST_OUTPUT_PATH=/tmp/test-output
HEADLESS=true
TEST_TIMEOUT=10000
SCREENSHOT_ON_FAILURE=true
RECORD_VIDEO=true
```

### GitHub Actions Configuration

```yaml
env:
  WEBSHOP_URL: http://localhost:5253/webshop.html
  HEADLESS: 'true'
  TEST_TIMEOUT: 10000

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - run: dotnet test
```

### Azure DevOps Configuration

```yaml
variables:
  WEBSHOP_URL: 'http://localhost:5253/webshop.html'
  HEADLESS: 'true'

steps:
  - task: DotNetCoreCLI@2
    inputs:
      command: 'test'
```

---

## Performance Configuration

### Test Execution Options

```csharp
// Parallel execution in xunit.json
{
  "parallelizeAssembly": true,
  "parallelizeTestCollections": true
}
```

### Maximize Test Speed

```csharp
// Increase retry attempts but keep short timeout
public async Task SafeClickAsync(string selector, int maxRetries = 5)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            await locator.ClickAsync(new LocatorClickOptions { Timeout = 1000 });
            return;
        }
        catch (PlaywrightException) when (i < maxRetries - 1)
        {
            await Task.Delay(200); // Short delay between retries
        }
    }
}
```

---

## Trace Recording Configuration

### Detailed Tracing

```csharp
await _page.Context.Tracing.StartAsync(new TracingStartOptions());
// ... test code ...
await _page.Context.Tracing.StopAsync(new TracingStopOptions 
{ 
    Path = tracePath 
});
```

### Trace Only on Failure

```csharp
private bool _shouldSaveTrace = false;

[Fact]
public async Task Test_Method()
{
    try
    {
        // Test code
    }
    catch
    {
        _shouldSaveTrace = true;
        throw;
    }
}

public async Task DisposeAsync()
{
    if (_shouldSaveTrace)
    {
        await _basePage.StopTraceAsync("test");
    }
}
```

---

## Advanced Configuration

### Feature Flags for Test Groups

```csharp
public class TestFeatureFlags
{
    public bool EnableScreenshots { get; set; } = true;
    public bool EnableVideoRecording { get; set; } = true;
    public bool EnableTraceRecording { get; set; } = true;
    public bool EnableAccessibilityChecks { get; set; } = true;
    public bool EnableSecurityTests { get; set; } = false;
}

// Use in tests
if (_featureFlags.EnableSecurityTests)
{
    // Run security tests
}
```

### Dynamic Configuration Loading

```csharp
public static TestConfig LoadFromFile(string configPath)
{
    var json = File.ReadAllText(configPath);
    return JsonConvert.DeserializeObject<TestConfig>(json);
}
```

---

## Configuration Best Practices

1. **Use Environment Variables** - For CI/CD flexibility
2. **Separate Dev/Staging/Prod URLs** - Different environments
3. **Reasonable Timeouts** - Balance between reliability and speed
4. **Enable Artifacts Only When Needed** - Videos/traces consume space
5. **Document Your Configuration** - Keep README updated
6. **Version Your Config** - Track changes to settings
7. **Use Feature Flags** - Toggle test categories easily
8. **Default to Safe Values** - Conservative timeouts and retries

---

**Last Updated:** January 27, 2026
