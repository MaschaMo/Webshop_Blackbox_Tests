using System.Threading.Tasks;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Pages
{
    public abstract class BasePage
    {
        protected readonly IPage Page;

        protected BasePage(IPage page)
        {
            Page = page;
        }

        public async Task<bool> HasNoClientErrorsAsync()
        {
            var errors = await Page.EvaluateAsync<string[]>(@"() => {
                const entries = window.__playwrightConsoleErrors || [];
                return entries;
            }");
            return errors is { Length: 0 };
        }
    }
}
