using System.Threading.Tasks;
using WebShopTests.BlackBox.Gemini_2._5_no_MCP.Helpers;
using Xunit;
using Microsoft.Playwright;
using FluentAssertions;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.Tests
{
    /// <summary>
    /// Tests for responsive design across different viewports.
    /// </summary>
    [Trait("Model", TestCategories.Gemini25)]
    public class ResponsiveTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;
        private const string BaseUrl = "http://localhost:5253/";

        public ResponsiveTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Theory]
        [InlineData(1920, 1080)] // Desktop
        [InlineData(768, 1024)]  // Tablet
        [InlineData(375, 667)]   // Mobile
        public async Task PageLayoutShouldBeResponsive(int width, int height)
        {
            try
            {
                await _fixture.Page!.SetViewportSizeAsync(width, height);
                await _fixture.Page.GotoAsync(BaseUrl + "webshop.html");

                // Example assertion: Check if a key element is visible
                var mainContainer = _fixture.Page.Locator("main");
                (await mainContainer.IsVisibleAsync()).Should().BeTrue($"Main container should be visible on a {width}x{height} viewport.");
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure($"{nameof(PageLayoutShouldBeResponsive)}-{width}x{height}");
                throw;
            }
        }
    }
}
