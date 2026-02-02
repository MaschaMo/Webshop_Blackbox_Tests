using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Claude_Haiku_45
{
    /// <summary>
    /// Base fixture for WebShop tests using Playwright
    /// Handles browser initialization, navigation, and common operations
    /// </summary>
    public class WebShopFixture : IAsyncLifetime
    {
        private IBrowserContext? _context;
        private IPage? _page;
        private IBrowser? _browser;

        public IPage Page => _page ?? throw new InvalidOperationException("Page not initialized");
        
        private const string BaseUrl = "http://localhost:5253/webshop.html";
        private const int DefaultTimeout = 10000; // 10 seconds

        public async Task InitializeAsync()
        {
            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync(new()
            {
                Headless = true,
                Args = new[] { "--disable-web-resources" }
            });

            _context = await _browser.NewContextAsync(new()
            {
                ViewportSize = new() { Width = 1920, Height = 1080 },
                IgnoreHTTPSErrors = true
            });

            _page = await _context.NewPageAsync();
            _page.SetDefaultTimeout(DefaultTimeout);
        }

        public async Task DisposeAsync()
        {
            if (_page != null)
                await _page.CloseAsync();
            
            if (_context != null)
                await _context.CloseAsync();
            
            if (_browser != null)
                await _browser.CloseAsync();
        }

        /// <summary>
        /// Navigate to the webshop homepage
        /// </summary>
        public async Task NavigateToWebShopAsync()
        {
            await Page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        }

        /// <summary>
        /// Take a screenshot for test documentation
        /// </summary>
        public async Task TakeScreenshotAsync(string fileName)
        {
            var screenshotPath = Path.Combine("screenshots", fileName);
            Directory.CreateDirectory("screenshots");
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath, FullPage = true });
        }

        /// <summary>
        /// Get all product cards on the page
        /// </summary>
        public async Task<IReadOnlyList<IElementHandle>> GetAllProductsAsync()
        {
            await Page.WaitForSelectorAsync("[role='article']", new PageWaitForSelectorOptions { Timeout = DefaultTimeout });
            return await Page.QuerySelectorAllAsync("[role='article']");
        }

        /// <summary>
        /// Get product by name
        /// </summary>
        public async Task<IElementHandle?> GetProductByNameAsync(string productName)
        {
            return await Page.QuerySelectorAsync($"text={productName}");
        }

        /// <summary>
        /// Click "Add to Cart" for a specific product
        /// </summary>
        public async Task AddProductToCartAsync(string productName)
        {
            var product = await GetProductByNameAsync(productName);
            if (product == null)
                throw new InvalidOperationException($"Product '{productName}' not found");

            // Find the "In den Warenkorb" button near this product
            await Page.Locator($":has-text('{productName}') >> :has-text('In den Warenkorb')").First.ClickAsync();
        }

        /// <summary>
        /// Get current cart count
        /// </summary>
        public async Task<int> GetCartCountAsync()
        {
            var cartText = await Page.Locator("text=Warenkorb").TextContentAsync();
            var match = System.Text.RegularExpressions.Regex.Match(cartText ?? "", @"\((\d+)\)");
            return match.Success ? int.Parse(match.Groups[1].Value) : 0;
        }

        /// <summary>
        /// Click the cart button to open/view cart
        /// </summary>
        public async Task OpenCartAsync()
        {
            await Page.Locator("text=Warenkorb").ClickAsync();
        }

        /// <summary>
        /// Click the login button
        /// </summary>
        public async Task ClickLoginAsync()
        {
            await Page.Locator("text=Login").ClickAsync();
        }

        /// <summary>
        /// Wait for element to be visible
        /// </summary>
        public async Task WaitForElementAsync(string selector)
        {
            await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions { Timeout = DefaultTimeout });
        }

        /// <summary>
        /// Get all clickable elements on the page
        /// </summary>
        public async Task<IReadOnlyList<IElementHandle>> GetAllClickableElementsAsync()
        {
            return await Page.QuerySelectorAllAsync("button, a, [role='button'], input[type='button'], input[type='submit']");
        }

        /// <summary>
        /// Check if element is visible
        /// </summary>
        public async Task<bool> IsElementVisibleAsync(string selector)
        {
            try
            {
                await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions { Timeout = 2000 });
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get error message from validation
        /// </summary>
        public async Task<string?> GetErrorMessageAsync()
        {
            var errorElement = await Page.QuerySelectorAsync("[role='alert'], .error, .validation-error");
            return errorElement != null ? await errorElement.TextContentAsync() : null;
        }

        /// <summary>
        /// Measure page load time
        /// </summary>
        public async Task<long> MeasurePageLoadTimeAsync()
        {
            var startTime = DateTime.UtcNow;
            await NavigateToWebShopAsync();
            var loadTime = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
            return loadTime;
        }
    }
}
