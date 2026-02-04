using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5
{
    public class BaseTest : PageTest
    {
        public const string BaseUrl = "http://localhost:5253/webshop.html";

        [SetUp]
        public async Task BaseSetup()
        {
            await Context.Tracing.StartAsync(new()
            {
                Title = TestContext.CurrentContext.Test.Name,
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
        }

        [TearDown]
        public async Task BaseTearDown()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                await Context.Tracing.StopAsync(new()
                {
                    Path = $"../../../test-results/gpt5_promptc/traces/{TestContext.CurrentContext.Test.Name}-trace.zip"
                });
            }
        }
    }
}
