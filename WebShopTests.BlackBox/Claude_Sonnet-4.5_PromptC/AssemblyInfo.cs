using Xunit;

/// <summary>
/// XUnit configuration for test execution
/// Controls parallel execution and test collection behavior
/// </summary>
[assembly: CollectionBehavior(DisableTestParallelization = false, MaxParallelThreads = 4)]
[assembly: TestFramework("Microsoft.Playwright.Xunit.PlaywrightTestFramework", "Microsoft.Playwright.Xunit")]

namespace WebShopTests.BlackBox.Claude_Sonnet45_PromptC;
