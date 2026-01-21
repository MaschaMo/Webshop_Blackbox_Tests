using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Helpers;

/// <summary>
/// Helper class for managing screenshots and traces during test execution
/// </summary>
public class ScreenshotHelper
{
    private readonly IPage _page;
    private readonly string _testName;
    private readonly string _screenshotDir;
    private readonly string _traceDir;
    private int _stepCounter;

    public ScreenshotHelper(IPage page, string testName)
    {
        _page = page;
        _testName = testName;
        _screenshotDir = Path.Combine("test-results", "screenshots", testName);
        _traceDir = Path.Combine("test-results", "traces", testName);
        _stepCounter = 0;

        // Ensure directories exist
        Directory.CreateDirectory(_screenshotDir);
        Directory.CreateDirectory(_traceDir);
    }

    /// <summary>
    /// Capture screenshot for a specific test step
    /// </summary>
    public async Task CaptureStepScreenshotAsync(string stepName)
    {
        _stepCounter++;
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var filename = $"{_stepCounter:D2}_{stepName}_{timestamp}.png";
        var filepath = Path.Combine(_screenshotDir, filename);

        await _page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = filepath,
            FullPage = true
        });
    }

    /// <summary>
    /// Capture screenshot on failure
    /// </summary>
    public async Task CaptureFailureScreenshotAsync(string failureReason)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var filename = $"failure_{failureReason}_{timestamp}.png";
        var filepath = Path.Combine(_screenshotDir, filename);

        await _page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = filepath,
            FullPage = true
        });
    }

    /// <summary>
    /// Start tracing for the test
    /// </summary>
    public async Task StartTracingAsync()
    {
        await _page.Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    /// <summary>
    /// Stop tracing and save trace file
    /// </summary>
    public async Task StopTracingAsync()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var filename = $"trace_{timestamp}.zip";
        var filepath = Path.Combine(_traceDir, filename);

        await _page.Context.Tracing.StopAsync(new TracingStopOptions
        {
            Path = filepath
        });
    }

    /// <summary>
    /// Attach console logger to page
    /// </summary>
    public static void AttachConsoleLogger(IPage page)
    {
        page.Console += (_, msg) =>
        {
            Console.WriteLine($"[Browser Console - {msg.Type}] {msg.Text}");
        };

        page.PageError += (_, error) =>
        {
            Console.WriteLine($"[Browser Error] {error}");
        };
    }

    /// <summary>
    /// Create HTML report for test execution
    /// </summary>
    public static async Task CreateHtmlReportAsync(string testName, List<string> steps, bool passed)
    {
        var reportDir = Path.Combine("test-results", "reports");
        Directory.CreateDirectory(reportDir);

        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var filename = $"{testName}_{(passed ? "success" : "failure")}_{timestamp}.html";
        var filepath = Path.Combine(reportDir, filename);

        var html = $@"<!DOCTYPE html>
<html>
<head>
    <title>Test Report - {testName}</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 20px; }}
        .header {{ background-color: {(passed ? "#4CAF50" : "#f44336")}; color: white; padding: 20px; }}
        .steps {{ margin-top: 20px; }}
        .step {{ padding: 10px; margin: 5px 0; background-color: #f5f5f5; border-left: 4px solid #2196F3; }}
        .timestamp {{ color: #666; font-size: 0.9em; }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>Test Report: {testName}</h1>
        <p>Status: {(passed ? "PASSED" : "FAILED")}</p>
        <p class='timestamp'>Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
    </div>
    <div class='steps'>
        <h2>Test Steps:</h2>
        {string.Join("", steps.Select((s, i) => $"<div class='step'><strong>Step {i + 1}:</strong> {s}</div>"))}
    </div>
</body>
</html>";

        await File.WriteAllTextAsync(filepath, html);
    }
}
