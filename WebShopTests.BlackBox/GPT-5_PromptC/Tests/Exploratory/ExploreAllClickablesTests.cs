using System.Threading.Tasks;
using Microsoft.Playwright;
using WebShopTests.BlackBox.GPT5PromptC.Utils.Exploration;
using Xunit;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.GPT5PromptC.Tests.Exploratory
{
    [Trait("Model", TestCategories.GPT5)]
    public class ExploreAllClickablesTests : BaseUiTest
    {
        [Fact(DisplayName = "Explore All Clickables & Navigate Application")]
        public async Task Explore_All_Clickables_Navigate_Application()
        {
            await GoHomeAsync();
            await Page.AddInitScriptAsync(@"() => {
                window.__playwrightConsoleErrors = [];
                window.addEventListener('error', e => window.__playwrightConsoleErrors.push(e.message));
            }");

            var explorer = new UiExplorer(Page);
            var visited = await explorer.ExploreAsync(maxPages: 40);

            Assert.NotEmpty(visited);
        }
    }
}
