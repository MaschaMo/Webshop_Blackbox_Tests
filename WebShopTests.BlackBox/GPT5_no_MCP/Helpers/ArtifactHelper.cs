using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5NoMCP.Helpers;

public class ArtifactHelper
{
    private readonly IPage _page;
    private readonly string _testName;

    public ArtifactHelper(IPage page, string testName)
    {
        _page = page;
        _testName = Sanitize(testName);
    }

    private static string ResultsDir(string sub) => Path.Combine(Directory.GetCurrentDirectory(), "test-results", sub);

    public async Task StartTracingAsync()
    {
        Directory.CreateDirectory(ResultsDir("traces"));
        await _page.Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    public async Task<string> StopTracingAsync()
    {
        var file = Path.Combine(ResultsDir("traces"), $"{_testName}_trace_{Timestamp()}.zip");
        await _page.Context.Tracing.StopAsync(new TracingStopOptions { Path = file });
        return file;
    }

    public async Task<string> ScreenshotAsync(string step = "step")
    {
        var dir = ResultsDir("screenshots");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, $"{_testName}_{Sanitize(step)}_{Timestamp()}.png");
        await _page.ScreenshotAsync(new PageScreenshotOptions { Path = file, FullPage = true });
        return file;
    }

    public async Task<string> HtmlAsync(string step = "html")
    {
        var dir = ResultsDir("html");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, $"{_testName}_{Sanitize(step)}_{Timestamp()}.html");
        var html = await _page.ContentAsync();
        await File.WriteAllTextAsync(file, html);
        return file;
    }

    public async Task<string> ReportAsync(string status, string? error = null)
    {
        var dir = ResultsDir("reports");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, $"{_testName}_report_{Timestamp()}.txt");
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Test: {_testName}");
        sb.AppendLine($"Status: {status}");
        sb.AppendLine($"URL: {_page.Url}");
        if (!string.IsNullOrEmpty(error)) { sb.AppendLine("Error:"); sb.AppendLine(error); }
        await File.WriteAllTextAsync(file, sb.ToString());
        return file;
    }

    private static string Sanitize(string s)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Join("_", s.Split(invalid, StringSplitOptions.RemoveEmptyEntries)).Replace(" ", "_");
    }

    private static string Timestamp() => DateTime.Now.ToString("yyyyMMdd_HHmmss");
}
