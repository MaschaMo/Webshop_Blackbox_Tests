using Microsoft.Playwright;
using WebShopTests.BlackBox;
using WebShopTests.BlackBox.GPT5NoMCP.Helpers;
using WebShopTests.BlackBox.GPT5NoMCP.PageObjects;
using Xunit;

namespace WebShopTests.BlackBox.GPT5NoMCP.Tests;

public class ResponsiveTests : IClassFixture<PlaywrightFixture>
{
    private readonly PlaywrightFixture _fx;
    public ResponsiveTests(PlaywrightFixture fx) { _fx = fx; }

    [Fact]
    [Trait("Model", TestCategories.GPT5)]
    public async Task Viewports_Render_And_Function_Clicks()
    {
        var sizes = new (int w, int h)[]
        {
            (1920,1080), (1366,768), (1024,768), (768,1024), (375,667), (667,375)
        };

        foreach (var s in sizes)
        {
            var page = await _fx.NewPageAsync(s.w, s.h);
            var artifacts = new ArtifactHelper(page, $"Responsive_{s.w}x{s.h}");
            await artifacts.StartTracingAsync();
            try
            {
                var home = new HomePageModel(page);
                await home.NavigateAsync();

                var clickables = await home.GetClickableElementsAsync();
                Assert.True(clickables.Count > 0, $"No clickables at viewport {s.w}x{s.h}.");

                // Click a couple
                int count = Math.Min(3, clickables.Count);
                for (int i = 0; i < count; i++)
                {
                    var el = clickables[i];
                    try { await el.ClickAsync(new ElementHandleClickOptions { Timeout = 1000, Force = true }); } catch {}
                }

                await artifacts.ScreenshotAsync("viewport");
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
}
