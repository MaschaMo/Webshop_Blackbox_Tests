using Microsoft.Playwright;
using WebShopTests.BlackBox;
using WebShopTests.BlackBox.GPT5NoMCP.Helpers;
using WebShopTests.BlackBox.GPT5NoMCP.PageObjects;
using Xunit;

namespace WebShopTests.BlackBox.GPT5NoMCP.Tests;

public class FormValidationTests : IClassFixture<PlaywrightFixture>
{
    private readonly PlaywrightFixture _fx;
    public FormValidationTests(PlaywrightFixture fx) { _fx = fx; }

    [Fact]
    [Trait("Model", TestCategories.GPT5)]
    public async Task Fill_Forms_With_Valid_And_Invalid_Data()
    {
        var page = await _fx.NewPageAsync();
        var artifacts = new ArtifactHelper(page, nameof(Fill_Forms_With_Valid_And_Invalid_Data));
        await artifacts.StartTracingAsync();

        try
        {
            var home = new HomePageModel(page);
            await home.NavigateAsync();

            var inputs = await home.GetFormInputsAsync();
            Assert.True(inputs.Count > 0, "No form inputs found on the page.");

            // Valid data
            foreach (var input in inputs)
            {
                if (!await input.IsVisibleAsync()) continue; // skip hidden inputs to avoid timeouts
                var type = await input.GetAttributeAsync("type") ?? "text";
                var tag = await input.EvaluateAsync<string>("e => e.tagName.toLowerCase()");

                if (tag == "select")
                {
                    var options = await page.QuerySelectorAllAsync("select option");
                    if (options.Count > 0)
                    {
                        var val = await options[0].GetAttributeAsync("value");
                        if (!string.IsNullOrEmpty(val)) await input.SelectOptionAsync(val);
                    }
                }
                else if (type is "email")
                {
                    await input.FillAsync($"valid_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}@example.com");
                }
                else if (type is "number")
                {
                    await input.FillAsync("123");
                }
                else if (type is "tel")
                {
                    await input.FillAsync("555-123-4567");
                }
                else
                {
                    await input.FillAsync("Test Value");
                }
            }

            await artifacts.ScreenshotAsync("forms-valid");

            // Invalid data cases for common types
            foreach (var input in inputs)
            {
                if (!await input.IsVisibleAsync()) continue;
                var type = await input.GetAttributeAsync("type") ?? "text";
                if (type is "email")
                {
                    await input.FillAsync("invalid");
                    // Attempt submit heuristically
                    var submit = await page.QuerySelectorAsync("input[type=submit], button[type=submit], button");
                    if (submit != null)
                    {
                        try { await submit.ClickAsync(new ElementHandleClickOptions { Force = true }); } catch {}
                    }
                }
                else if (type is "number")
                {
                    await input.FillAsync("abc");
                }
            }

            await artifacts.ScreenshotAsync("forms-invalid");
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
