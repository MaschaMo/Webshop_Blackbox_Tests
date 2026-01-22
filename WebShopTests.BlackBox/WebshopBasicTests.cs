using Microsoft.Playwright;
using System;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox
{
    [Collection("Browser collection")]
    public class WebshopBasicTests : IAsyncLifetime
    {
        private IPlaywright _playwright = null!;
        private IBrowser _browser = null!;
        private IPage _page = null!;
        private readonly string _baseUrl = "http://localhost:5253/webshop.html";

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = false });
            _page = await _browser.NewPageAsync();
            _page.SetDefaultTimeout(30000);
        }

        public async Task DisposeAsync()
        {
            await _page.CloseAsync();
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task ApplicationLoads_Successfully()
        {
            await _page.GotoAsync(_baseUrl);
            var title = await _page.TitleAsync();
            Assert.Contains("Webshop", title);
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task LoginButton_IsVisible()
        {
            await _page.GotoAsync(_baseUrl);
            var loginBtn = _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Login" });
            await Assertions.Expect(loginBtn).ToBeVisibleAsync();
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task SearchBox_IsVisible()
        {
            await _page.GotoAsync(_baseUrl);
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await Assertions.Expect(searchBox).ToBeVisibleAsync();
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task Products_AreDisplayed()
        {
            await _page.GotoAsync(_baseUrl);
            var products = _page.Locator("button:has-text('In den Warenkorb')");
            var count = await products.CountAsync();
            Assert.True(count > 0, "Should display at least one product");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task LoginModal_Opens_OnLoginClick()
        {
            await _page.GotoAsync(_baseUrl);
            var loginBtn = _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Login" });
            await loginBtn.ClickAsync();
            
            var modal = _page.Locator("text=Login / Registrierung");
            await Assertions.Expect(modal).ToBeVisibleAsync();
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task SearchFilters_Products_InRealTime()
        {
            await _page.GotoAsync(_baseUrl);
            
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("Laptop");
            await _page.WaitForTimeoutAsync(500);
            
            var products = _page.Locator("button:has-text('In den Warenkorb')");
            var count = await products.CountAsync();
            Assert.True(count > 0, "Should find Laptop products");
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task EmptySearch_ShowsNoResults()
        {
            await _page.GotoAsync(_baseUrl);
            
            var searchBox = _page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchBox.FillAsync("NonExistentProduct12345XYZ");
            await _page.WaitForTimeoutAsync(500);
            
            var products = _page.Locator("button:has-text('In den Warenkorb')");
            var count = await products.CountAsync();
            Assert.Equal(0, count);
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task CartButton_IsVisible()
        {
            await _page.GotoAsync(_baseUrl);
            var cartBtn = _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Warenkorb" });
            await Assertions.Expect(cartBtn).ToBeVisibleAsync();
        }

        [Trait("Model", TestCategories.ClaudeHaiku45)]
        [Fact]
        public async Task LoginModal_ClosesOnCancel()
        {
            await _page.GotoAsync(_baseUrl);
            
            var loginBtn = _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Login" });
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(300);
            
            var cancelBtn = _page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Abbrechen" });
            await cancelBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(300);
            
            var modal = _page.Locator("text=Login / Registrierung");
            var visible = await modal.IsVisibleAsync();
            Assert.False(visible);
        }
    }
}
