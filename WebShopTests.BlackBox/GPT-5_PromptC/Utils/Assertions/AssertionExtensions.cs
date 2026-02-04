using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Utils.Assertions
{
    public static class AssertionExtensions
    {
        public static async Task ShouldBeVisibleAsync(this ILocator locator, string because = "")
        {
            await locator.First.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });
            (await locator.First.IsVisibleAsync()).Should().BeTrue(because);
        }

        public static async Task ShouldHaveNoHorizontalScrollAsync(this IPage page)
        {
            var noOverflow = await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth <= window.innerWidth + 1");
            noOverflow.Should().BeTrue("page should not overflow horizontally");
        }
    }
}
