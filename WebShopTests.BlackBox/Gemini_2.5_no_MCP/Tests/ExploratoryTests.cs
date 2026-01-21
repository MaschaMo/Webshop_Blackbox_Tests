using System.Threading.Tasks;
using WebShopTests.BlackBox.Gemini_2._5_no_MCP.Helpers;
using Xunit;
using Microsoft.Playwright;
using FluentAssertions;
using System.Linq;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.Tests
{
    /// <summary>
    /// Exploratory tests that dynamically discover and interact with elements.
    /// </summary>
    [Trait("Model", TestCategories.Gemini25)]
    public class ExploratoryTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;
        private const string BaseUrl = "http://localhost:5253/";

        public ExploratoryTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task DiscoverAndClickAllLinksAndButtons()
        {
            try
            {
                await _fixture.Page!.GotoAsync(BaseUrl + "webshop.html");

                var links = await _fixture.Page.QuerySelectorAllAsync("a");
                for (int i = 0; i < links.Count; i++)
                {
                    // Re-fetch the link collection in each iteration to avoid stale elements
                    var currentLinks = await _fixture.Page.QuerySelectorAllAsync("a");
                    if (i >= currentLinks.Count) break; // Stop if the number of links changes

                    var link = currentLinks[i];
                    var href = await link.GetAttributeAsync("href");
                    if (!string.IsNullOrEmpty(href) && href != "#" && !href.StartsWith("javascript"))
                    {
                        await _fixture.Page.GotoAsync(new System.Uri(new System.Uri(BaseUrl), href).ToString());
                        (await _fixture.Page.TitleAsync()).Should().NotBeNullOrEmpty();
                        await _fixture.Page.GoBackAsync();
                    }
                }
                 await _fixture.Page!.GotoAsync(BaseUrl + "webshop.html");


                var buttons = await _fixture.Page.QuerySelectorAllAsync("button");
                foreach (var button in buttons)
                {
                    if (await button.IsVisibleAsync() && await button.IsEnabledAsync())
                    {
                        await button.ClickAsync();
                        // Add assertion here if a specific behavior is expected
                    }
                }
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure(nameof(DiscoverAndClickAllLinksAndButtons));
                throw;
            }
        }

        [Fact]
        public async Task IdentifyAndFillForms()
        {
            try
            {
                await _fixture.Page!.GotoAsync(BaseUrl + "checkout.html");

                var forms = await _fixture.Page.QuerySelectorAllAsync("form");
                forms.Should().NotBeEmpty();

                var inputs = await forms.First().QuerySelectorAllAsync("input");
                foreach (var input in inputs)
                {
                    var type = await input.GetAttributeAsync("type");
                    var name = await input.GetAttributeAsync("name");

                    if (type == "text" || type == "email" || type == "tel")
                    {
                        await input.FillAsync("test data");
                    }
                    else if (type == "number")
                    {
                        await input.FillAsync("12345");
                    }
                }
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure(nameof(IdentifyAndFillForms));
                throw;
            }
        }
    }
}
