using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Threading.Tasks;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.Gemini_2._5
{
    [TestFixture]
    public class ResponsiveTests : BaseTest
    {
        [Test]
        [Category(TestCategories.Gemini_2_5)]
        [TestCase(1920, 1080)]
        [TestCase(1366, 768)]
        [TestCase(375, 667)] // iPhone 6/7/8
        public async Task Responsive_Layout_Check(int width, int height)
        {
            await Page.SetViewportSizeAsync(width, height);
            await Page.GotoAsync(BaseUrl);
            // Add assertions here to check if the layout is correct for the given viewport
            // For example, check if a mobile menu is visible on smaller screens
        }
    }
}
