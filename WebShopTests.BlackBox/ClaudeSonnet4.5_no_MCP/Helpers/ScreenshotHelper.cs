using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45NoMCP.Helpers;

/// <summary>
/// Helper class for managing screenshots and traces
/// </summary>
public class ScreenshotHelper
{
    private readonly IPage _page;
    private readonly string _outputDirectory;
    private readonly string _testName;

    public ScreenshotHelper(IPage page, string testName, string? outputDirectory = null)
    {
        _page = page;
        _testName = SanitizeFileName(testName);
        _outputDirectory = outputDirectory ?? Path.Combine(
            Directory.GetCurrentDirectory(), 
            "test-results", 
            "screenshots"
        );
        
        // Ensure directory exists
        Directory.CreateDirectory(_outputDirectory);
    }

    /// <summary>
    /// Take screenshot on test failure
    /// </summary>
    public async Task<string> CaptureFailureScreenshotAsync(string stepName = "failure")
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{_testName}_{stepName}_{timestamp}.png";
        var filePath = Path.Combine(_outputDirectory, fileName);

        await _page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = filePath,
            FullPage = true
        });

        return filePath;
    }

    /// <summary>
    /// Take screenshot for specific test step
    /// </summary>
    public async Task<string> CaptureStepScreenshotAsync(string stepName)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var sanitizedStep = SanitizeFileName(stepName);
        var fileName = $"{_testName}_{sanitizedStep}_{timestamp}.png";
        var filePath = Path.Combine(_outputDirectory, fileName);

        await _page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = filePath,
            FullPage = true
        });

        return filePath;
    }

    /// <summary>
    /// Take screenshot of specific element
    /// </summary>
    public async Task<string> CaptureElementScreenshotAsync(string selector, string elementName)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var sanitizedName = SanitizeFileName(elementName);
        var fileName = $"{_testName}_element_{sanitizedName}_{timestamp}.png";
        var filePath = Path.Combine(_outputDirectory, fileName);

        var element = await _page.QuerySelectorAsync(selector);
        if (element != null)
        {
            await element.ScreenshotAsync(new ElementHandleScreenshotOptions
            {
                Path = filePath
            });
        }

        return filePath;
    }

    /// <summary>
    /// Capture screenshot for different viewport sizes
    /// </summary>
    public async Task<List<string>> CaptureResponsiveScreenshotsAsync()
    {
        var screenshots = new List<string>();
        var viewports = new Dictionary<string, (int width, int height)>
        {
            { "desktop", (1920, 1080) },
            { "tablet", (768, 1024) },
            { "mobile", (375, 667) },
            { "mobile_landscape", (667, 375) }
        };

        foreach (var (name, size) in viewports)
        {
            await _page.SetViewportSizeAsync(size.width, size.height);
            await Task.Delay(500); // Wait for layout adjustment

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"{_testName}_{name}_{size.width}x{size.height}_{timestamp}.png";
            var filePath = Path.Combine(_outputDirectory, fileName);

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = filePath,
                FullPage = true
            });

            screenshots.Add(filePath);
        }

        return screenshots;
    }

    /// <summary>
    /// Start tracing for debugging
    /// </summary>
    public async Task StartTracingAsync()
    {
        var tracesDir = Path.Combine(
            Directory.GetCurrentDirectory(),
            "test-results",
            "traces"
        );
        Directory.CreateDirectory(tracesDir);

        await _page.Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    /// <summary>
    /// Stop tracing and save
    /// </summary>
    public async Task<string> StopTracingAsync()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{_testName}_trace_{timestamp}.zip";
        var tracesDir = Path.Combine(
            Directory.GetCurrentDirectory(),
            "test-results",
            "traces"
        );
        var filePath = Path.Combine(tracesDir, fileName);

        await _page.Context.Tracing.StopAsync(new TracingStopOptions
        {
            Path = filePath
        });

        return filePath;
    }

    /// <summary>
    /// Capture page HTML for debugging
    /// </summary>
    public async Task<string> CapturePageHtmlAsync(string stepName = "html")
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var sanitizedStep = SanitizeFileName(stepName);
        var fileName = $"{_testName}_{sanitizedStep}_{timestamp}.html";
        
        var htmlDir = Path.Combine(
            Directory.GetCurrentDirectory(),
            "test-results",
            "html"
        );
        Directory.CreateDirectory(htmlDir);
        
        var filePath = Path.Combine(htmlDir, fileName);

        var html = await _page.ContentAsync();
        await File.WriteAllTextAsync(filePath, html);

        return filePath;
    }

    /// <summary>
    /// Capture console logs
    /// </summary>
    public static List<string> ConsoleLogs { get; } = new();

    public static void AttachConsoleLogger(IPage page)
    {
        page.Console += (_, msg) =>
        {
            var logEntry = $"[{msg.Type}] {msg.Text}";
            ConsoleLogs.Add(logEntry);
        };
    }

    /// <summary>
    /// Save console logs to file
    /// </summary>
    public async Task<string> SaveConsoleLogsAsync()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{_testName}_console_{timestamp}.log";
        
        var logsDir = Path.Combine(
            Directory.GetCurrentDirectory(),
            "test-results",
            "logs"
        );
        Directory.CreateDirectory(logsDir);
        
        var filePath = Path.Combine(logsDir, fileName);

        await File.WriteAllLinesAsync(filePath, ConsoleLogs);
        ConsoleLogs.Clear();

        return filePath;
    }

    /// <summary>
    /// Create detailed test report
    /// </summary>
    public async Task<string> CreateTestReportAsync(
        string testStatus,
        string? errorMessage = null,
        List<string>? screenshots = null)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{_testName}_report_{timestamp}.txt";
        
        var reportsDir = Path.Combine(
            Directory.GetCurrentDirectory(),
            "test-results",
            "reports"
        );
        Directory.CreateDirectory(reportsDir);
        
        var filePath = Path.Combine(reportsDir, fileName);

        var report = new System.Text.StringBuilder();
        report.AppendLine($"Test Report: {_testName}");
        report.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine($"Status: {testStatus}");
        report.AppendLine($"URL: {_page.Url}");
        report.AppendLine();

        if (!string.IsNullOrEmpty(errorMessage))
        {
            report.AppendLine("Error Message:");
            report.AppendLine(errorMessage);
            report.AppendLine();
        }

        if (screenshots != null && screenshots.Count > 0)
        {
            report.AppendLine("Screenshots:");
            foreach (var screenshot in screenshots)
            {
                report.AppendLine($"  - {screenshot}");
            }
            report.AppendLine();
        }

        if (ConsoleLogs.Count > 0)
        {
            report.AppendLine("Console Logs:");
            foreach (var log in ConsoleLogs)
            {
                report.AppendLine($"  {log}");
            }
        }

        await File.WriteAllTextAsync(filePath, report.ToString());

        return filePath;
    }

    /// <summary>
    /// Sanitize filename to remove invalid characters
    /// </summary>
    private static string SanitizeFileName(string fileName)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", fileName.Split(invalid, StringSplitOptions.RemoveEmptyEntries));
        return sanitized.Replace(" ", "_");
    }

    /// <summary>
    /// Clean up old test results (keep last N days)
    /// </summary>
    public static void CleanupOldResults(int daysToKeep = 7)
    {
        var testResultsDir = Path.Combine(Directory.GetCurrentDirectory(), "test-results");
        
        if (!Directory.Exists(testResultsDir))
            return;

        var cutoffDate = DateTime.Now.AddDays(-daysToKeep);

        foreach (var directory in Directory.GetDirectories(testResultsDir))
        {
            CleanupDirectory(directory, cutoffDate);
        }
    }

    private static void CleanupDirectory(string directory, DateTime cutoffDate)
    {
        foreach (var file in Directory.GetFiles(directory))
        {
            var fileInfo = new FileInfo(file);
            if (fileInfo.CreationTime < cutoffDate)
            {
                try
                {
                    fileInfo.Delete();
                }
                catch
                {
                    // Ignore errors during cleanup
                }
            }
        }

        foreach (var subDir in Directory.GetDirectories(directory))
        {
            CleanupDirectory(subDir, cutoffDate);
        }
    }
}
