namespace WebShopTests.BlackBox.Claude_Sonnet45_PromptC.Configuration;

/// <summary>
/// Configuration constants for test execution
/// </summary>
public static class TestConfiguration
{
    /// <summary>
    /// Base URL of the application under test
    /// </summary>
    public const string BaseUrl = "http://localhost:5253/webshop.html";

    /// <summary>
    /// Default timeout for page operations (milliseconds)
    /// </summary>
    public const int DefaultTimeout = 30000;

    /// <summary>
    /// Timeout for page load operations (milliseconds)
    /// </summary>
    public const int PageLoadTimeout = 60000;

    /// <summary>
    /// Default viewport width
    /// </summary>
    public const int DefaultViewportWidth = 1920;

    /// <summary>
    /// Default viewport height
    /// </summary>
    public const int DefaultViewportHeight = 1080;

    /// <summary>
    /// Maximum depth for page discovery
    /// </summary>
    public const int MaxDiscoveryDepth = 2;

    /// <summary>
    /// Screenshots directory
    /// </summary>
    public const string ScreenshotsDirectory = "test-results/screenshots";

    /// <summary>
    /// Videos directory
    /// </summary>
    public const string VideosDirectory = "test-results/videos";

    /// <summary>
    /// Traces directory
    /// </summary>
    public const string TracesDirectory = "test-results/traces";

    /// <summary>
    /// Reports directory
    /// </summary>
    public const string ReportsDirectory = "test-results/reports";

    /// <summary>
    /// HTML report directory
    /// </summary>
    public const string HtmlReportDirectory = "test-results/html";
}
