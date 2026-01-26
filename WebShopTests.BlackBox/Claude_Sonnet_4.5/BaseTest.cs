using Microsoft.Playwright;
using System.Diagnostics;

namespace WebShopTests.BlackBox.ClaudeSonnet45
{
    /// <summary>
    /// Base class for all webshop tests with common setup, teardown and helper methods
    /// </summary>
    public class BaseTest : IAsyncLifetime
    {
        protected IPlaywright? Playwright { get; private set; }
        protected IBrowser? Browser { get; private set; }
        protected IBrowserContext? Context { get; set; }
        protected IPage? Page { get; set; }
        
        protected const string BaseUrl = "http://localhost:5253/webshop.html";
        protected readonly string ScreenshotPath;
        protected readonly Stopwatch Stopwatch = new();
        
        public BaseTest()
        {
            var testDirectory = Path.Combine(
                Directory.GetCurrentDirectory(), 
                "Claude_Sonnet_4.5",
                "screenshots"
            );
            Directory.CreateDirectory(testDirectory);
            ScreenshotPath = testDirectory;
        }

        public async Task InitializeAsync()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
                SlowMo = 50 // Slight delay for stability
            });
            
            Context = await Browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
                RecordVideoDir = Path.Combine(ScreenshotPath, "..", "videos"),
                Locale = "de-DE"
            });
            
            Page = await Context.NewPageAsync();
            
            // Enable console message logging
            Page.Console += (_, msg) => Console.WriteLine($"[BROWSER] {msg.Type}: {msg.Text}");
        }

        public async Task DisposeAsync()
        {
            if (Page != null) await Page.CloseAsync();
            if (Context != null) await Context.CloseAsync();
            if (Browser != null) await Browser.CloseAsync();
            Playwright?.Dispose();
        }

        /// <summary>
        /// Navigate to the webshop homepage and wait for it to load
        /// </summary>
        protected async Task NavigateToHomePage()
        {
            ArgumentNullException.ThrowIfNull(Page);
            await Page.GotoAsync(BaseUrl);
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            
            // Wait for products to load
            await Page.WaitForSelectorAsync(".product-card", new PageWaitForSelectorOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });
        }

        /// <summary>
        /// Take a screenshot with a descriptive name
        /// </summary>
        protected async Task TakeScreenshot(string name)
        {
            ArgumentNullException.ThrowIfNull(Page);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var filename = $"{name}_{timestamp}.png";
            var path = Path.Combine(ScreenshotPath, filename);
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = path, FullPage = true });
            Console.WriteLine($"Screenshot saved: {filename}");
        }

        /// <summary>
        /// Measure and return execution time of an action
        /// </summary>
        protected async Task<TimeSpan> MeasureExecutionTime(Func<Task> action)
        {
            Stopwatch.Restart();
            await action();
            Stopwatch.Stop();
            return Stopwatch.Elapsed;
        }

        /// <summary>
        /// Register a new test user
        /// </summary>
        protected async Task RegisterUser(string username, string password)
        {
            ArgumentNullException.ThrowIfNull(Page);
            
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            
            await Page.GetByPlaceholder("Benutzername eingeben").FillAsync(username);
            await Page.GetByPlaceholder("Passwort eingeben").FillAsync(password);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }).ClickAsync();
            await Page.WaitForTimeoutAsync(1000);
        }

        /// <summary>
        /// Login with existing credentials
        /// </summary>
        protected async Task Login(string username, string password)
        {
            ArgumentNullException.ThrowIfNull(Page);
            
            await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await Page.WaitForTimeoutAsync(500);
            
            await Page.GetByPlaceholder("Benutzername eingeben").FillAsync(username);
            await Page.GetByPlaceholder("Passwort eingeben").FillAsync(password);
            await Page.Locator("button:has-text('Login')").Last.ClickAsync();
            await Page.WaitForTimeoutAsync(1000);
        }

        /// <summary>
        /// Add a product to cart by name
        /// </summary>
        protected async Task AddProductToCart(string productName)
        {
            ArgumentNullException.ThrowIfNull(Page);
            
            // Find the product card containing the product name
            var productCard = Page.Locator($".product-card:has-text('{productName}')").First;
            await productCard.Locator("button:has-text('In den Warenkorb')").ClickAsync();
            await Page.WaitForTimeoutAsync(500);
        }

        /// <summary>
        /// Search for products using the search input
        /// </summary>
        protected async Task SearchProducts(string searchTerm)
        {
            ArgumentNullException.ThrowIfNull(Page);
            
            var searchInput = Page.GetByPlaceholder("🔍 Produkte suchen...");
            await searchInput.ClearAsync();
            await searchInput.FillAsync(searchTerm);
            await Page.WaitForTimeoutAsync(1000); // Wait for filter to apply
        }

        /// <summary>
        /// Get the cart count from the cart button
        /// </summary>
        protected async Task<int> GetCartCount()
        {
            ArgumentNullException.ThrowIfNull(Page);
            
            // Use the specific cart button with ID "cartBtn"
            var cartButton = Page.Locator("#cartBtn");
            var text = await cartButton.TextContentAsync();
            
            // Extract number from "🛒 Warenkorb ( X )"
            var match = System.Text.RegularExpressions.Regex.Match(text ?? "", @"\((\d+)\)");
            return match.Success ? int.Parse(match.Groups[1].Value) : 0;
        }

        /// <summary>
        /// Open the shopping cart
        /// </summary>
        protected async Task OpenCart()
        {
            ArgumentNullException.ThrowIfNull(Page);
            // Use the specific cart button with ID "cartBtn"
            await Page.Locator("#cartBtn").ClickAsync();
            await Page.WaitForTimeoutAsync(1000);
        }

        /// <summary>
        /// Count visible product cards on the page
        /// </summary>
        protected async Task<int> CountVisibleProducts()
        {
            ArgumentNullException.ThrowIfNull(Page);
            
            var products = Page.Locator(".product-card");
            var count = await products.CountAsync();
            
            int visibleCount = 0;
            for (int i = 0; i < count; i++)
            {
                var isVisible = await products.Nth(i).IsVisibleAsync();
                if (isVisible) visibleCount++;
            }
            
            return visibleCount;
        }

        /// <summary>
        /// Wait for element to be visible with timeout
        /// </summary>
        protected async Task WaitForElement(string selector, int timeoutMs = 5000)
        {
            ArgumentNullException.ThrowIfNull(Page);
            await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = timeoutMs
            });
        }

        /// <summary>
        /// Check if an element exists on the page
        /// </summary>
        protected async Task<bool> ElementExists(string selector)
        {
            ArgumentNullException.ThrowIfNull(Page);
            var count = await Page.Locator(selector).CountAsync();
            return count > 0;
        }
    }
}
