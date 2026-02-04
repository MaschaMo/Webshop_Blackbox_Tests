using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Xunit;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.GPT5PromptC.Tests
{
    [Trait("Model", TestCategories.GPT5)]
    public abstract class BaseUiTest : PageTest
    {
        protected string BaseUrl => "http://localhost:5253/webshop.html";
        private string _artifactRoot = Path.Combine("test-results", "gpt5_promptc");
        private string _traceDir => Path.Combine(_artifactRoot, "traces");
        private string _screenshotDir => Path.Combine(_artifactRoot, "screenshots");

        public override async Task InitializeAsync()
        {
            Directory.CreateDirectory(_traceDir);
            Directory.CreateDirectory(_screenshotDir);
            await base.InitializeAsync();
            await Context.Tracing.StartAsync(new()
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
        }

        public override async Task DisposeAsync()
        {
            try
            {
                var name = $"{GetType().Name}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}";
                var tracePath = Path.Combine(_traceDir, name + ".zip");
                await Context.Tracing.StopAsync(new() { Path = tracePath });
                if (Page != null)
                {
                    var shotPath = Path.Combine(_screenshotDir, name + ".png");
                    await Page.ScreenshotAsync(new() { Path = shotPath, FullPage = true });
                }
            }
            catch
            {
                // ignore artifact errors to not mask test results
            }
            await base.DisposeAsync();
        }

        protected async Task GoHomeAsync()
        {
            await Page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
        }

        protected static string Ts() => DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff");
    }
}
