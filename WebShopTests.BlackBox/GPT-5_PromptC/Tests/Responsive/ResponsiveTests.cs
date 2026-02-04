using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using WebShopTests.BlackBox.GPT5PromptC.Utils.Assertions;
using Xunit;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.GPT5PromptC.Tests.Responsive
{
    [Trait("Model", TestCategories.GPT5)]
    public class ResponsiveTests : BaseUiTest
    {
        public static IEnumerable<object[]> Viewports => new List<object[]>
        {
            new object[] { 360, 640 },    // small mobile
            new object[] { 768, 1024 },   // tablet portrait
            new object[] { 1366, 768 },   // laptop
            new object[] { 1920, 1080 },  // desktop
        };

        [Theory(DisplayName = "Responsive viewports render without horizontal overflow")]
        [MemberData(nameof(Viewports))]
        public async Task Responsive_Viewports_No_Horizontal_Overflow(int width, int height)
        {
            await Page.SetViewportSizeAsync(width, height);
            await GoHomeAsync();
            await Page.ShouldHaveNoHorizontalScrollAsync();
        }
    }
}
