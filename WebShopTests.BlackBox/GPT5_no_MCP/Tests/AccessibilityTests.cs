using WebShopTests.BlackBox;
using WebShopTests.BlackBox.GPT5NoMCP.Helpers;
using WebShopTests.BlackBox.GPT5NoMCP.PageObjects;
using Xunit;

namespace WebShopTests.BlackBox.GPT5NoMCP.Tests;

public class AccessibilityTests : IClassFixture<PlaywrightFixture>
{
    private readonly PlaywrightFixture _fx;
    public AccessibilityTests(PlaywrightFixture fx) { _fx = fx; }

    [Fact]
    [Trait("Model", TestCategories.GPT5)]
    public async Task Check_Alt_Texts_Aria_Labels_Keyboard_Navigation()
    {
        var page = await _fx.NewPageAsync();
        var artifacts = new ArtifactHelper(page, nameof(Check_Alt_Texts_Aria_Labels_Keyboard_Navigation));
        await artifacts.StartTracingAsync();

        try
        {
            var home = new HomePageModel(page);
            await home.NavigateAsync();

            // Images must have non-empty alt
            var images = await home.GetImagesAsync();
            foreach (var img in images)
            {
                var alt = await img.GetAttributeAsync("alt") ?? string.Empty;
                Assert.True(alt.Trim().Length > 0, "Image without alt text detected.");
            }

            // ARIA labels for interactive elements where applicable
            var clickables = await home.GetClickableElementsAsync();
            foreach (var el in clickables)
            {
                var role = await el.GetAttributeAsync("role");
                var ariaLabel = await el.GetAttributeAsync("aria-label");
                if (!string.IsNullOrEmpty(role))
                {
                    Assert.True(!string.IsNullOrEmpty(ariaLabel), "Interactive element with role lacks aria-label.");
                }
            }

            // Keyboard navigation: Tab through first 15 elements and ensure focus changes
            var focusedSet = new HashSet<string>();
            for (int i = 0; i < 15; i++)
            {
                await page.Keyboard.PressAsync("Tab");
                var activeId = await page.EvaluateAsync<string>("() => document.activeElement && (document.activeElement.id || document.activeElement.outerHTML.substring(0, 60))");
                if (!string.IsNullOrEmpty(activeId)) focusedSet.Add(activeId);
            }
            Assert.True(focusedSet.Count > 1, "Keyboard navigation did not move focus between elements.");

            await artifacts.ScreenshotAsync("accessibility");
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
