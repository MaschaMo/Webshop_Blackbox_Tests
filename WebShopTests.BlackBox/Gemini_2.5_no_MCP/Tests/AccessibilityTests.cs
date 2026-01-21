using System.Threading.Tasks;
using WebShopTests.BlackBox.Gemini_2._5_no_MCP.Helpers;
using Xunit;
using Microsoft.Playwright;
using FluentAssertions;
using System.Collections.Generic;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.Tests
{
    /// <summary>
    /// Accessibility tests to ensure the webshop is usable by everyone.
    /// </summary>
    [Trait("Model", TestCategories.Gemini25)]
    public class AccessibilityTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;
        private const string BaseUrl = "http://localhost:5253/";

        public AccessibilityTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task AllImagesShouldHaveAltText()
        {
            try
            {
                await _fixture.Page!.GotoAsync(BaseUrl + "webshop.html");
                var images = await _fixture.Page.QuerySelectorAllAsync("img");
                foreach (var img in images)
                {
                    var alt = await img.GetAttributeAsync("alt");
                    alt.Should().NotBeNullOrEmpty("All images must have descriptive alt text.");
                }
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure(nameof(AllImagesShouldHaveAltText));
                throw;
            }
        }

        [Fact]
        public async Task AllFormInputsShouldHaveLabels()
        {
            try
            {
                await _fixture.Page!.GotoAsync(BaseUrl + "checkout.html");
                var inputs = await _fixture.Page.QuerySelectorAllAsync("input, textarea, select");
                foreach (var input in inputs)
                {
                    var id = await input.GetAttributeAsync("id");
                    if (!string.IsNullOrEmpty(id))
                    {
                        var label = await _fixture.Page.QuerySelectorAsync($"label[for='{id}']");
                        label.Should().NotBeNull($"Input with id '{id}' should have a corresponding label.");
                    }
                }
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure(nameof(AllFormInputsShouldHaveLabels));
                throw;
            }
        }
    }
}
