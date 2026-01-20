using Microsoft.Playwright;
using WebShopTests.BlackBox;
using WebShopTests.BlackBox.GPT5NoMCP.Helpers;
using WebShopTests.BlackBox.GPT5NoMCP.PageObjects;
using Xunit;

namespace WebShopTests.BlackBox.GPT5NoMCP.Tests;

[Collection("Playwright-GPT5-NoMCP")]
public class ExploratoryTests : IClassFixture<PlaywrightFixture>
{
    private readonly PlaywrightFixture _fx;
    public ExploratoryTests(PlaywrightFixture fx) { _fx = fx; }

    [Fact]
    [Trait("Model", TestCategories.GPT5)]
    public async Task Explore_All_Clickables_Navigate_Application()
    {
        var page = await _fx.NewPageAsync();
        var artifacts = new ArtifactHelper(page, nameof(Explore_All_Clickables_Navigate_Application));
        await artifacts.StartTracingAsync();

        try
        {
            var home = new HomePageModel(page);
            await home.NavigateAsync();

            // Discover clickable elements
            var clickables = await home.GetClickableElementsAsync();
            Assert.True(clickables.Count > 0, "No clickable elements discovered on the homepage.");

            // Click through elements with graceful handling
            int clicks = 0;
            foreach (var el in clickables)
            {
                var tag = await el.EvaluateAsync<string>("e => e.tagName.toLowerCase()") ?? "element";
                var text = (await el.TextContentAsync())?.Trim();
                try
                {
                    // Force click to avoid hidden/overlay blocks and skip scroll timeouts
                    await el.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true });
                    clicks++;
                }
                catch { /* ignore non-clickable or blocked */ }
            }

            Assert.True(clicks > 0, "No elements could be clicked during exploration.");
            await artifacts.ScreenshotAsync("after-exploration");
        }
        catch (Exception ex)
        {
            await artifacts.ScreenshotAsync("failure");
            await artifacts.HtmlAsync("failure-html");
            await artifacts.ReportAsync("Failed", ex.ToString());
            throw;
        }
        finally
        {
            await artifacts.StopTracingAsync();
        }
    }
}
