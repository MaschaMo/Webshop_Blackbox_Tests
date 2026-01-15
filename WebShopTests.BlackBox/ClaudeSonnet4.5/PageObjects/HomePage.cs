using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45.PageObjects;

/// <summary>
/// Page Object for the Webshop Homepage
/// Handles product browsing, search, and navigation to cart/login
/// </summary>
public class HomePage
{
    private readonly IPage _page;
    private readonly string _baseUrl;

    // Locators
    private ILocator LoginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    private ILocator CartButton => _page.GetByRole(AriaRole.Button, new() { NameRegex = new(@"🛒 Warenkorb.*") });
    private ILocator SearchInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "🔍 Produkte suchen..." });
    private ILocator ProductGrid => _page.Locator("#productGrid");
    private ILocator ProductCards => _page.Locator(".product-card");
    private ILocator PageTitle => _page.Locator("h1");
    private ILocator ProductsHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Unsere Produkte" });

    public HomePage(IPage page, string baseUrl = "http://localhost:5253/webshop.html")
    {
        _page = page;
        _baseUrl = baseUrl;
    }

    public async Task NavigateAsync()
    {
        await _page.GotoAsync(_baseUrl);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task<bool> IsPageLoadedAsync()
    {
        try
        {
            await PageTitle.WaitForAsync(new() { Timeout = 5000 });
            await ProductsHeading.WaitForAsync(new() { Timeout = 5000 });
            return await PageTitle.IsVisibleAsync() && await ProductsHeading.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task ClickLoginButtonAsync()
    {
        await LoginButton.ClickAsync();
    }

    public async Task ClickCartButtonAsync()
    {
        await CartButton.ClickAsync();
    }

    public async Task<string> GetCartItemCountAsync()
    {
        var cartText = await CartButton.TextContentAsync();
        var match = System.Text.RegularExpressions.Regex.Match(cartText ?? "", @"\((\d+)\)");
        return match.Success ? match.Groups[1].Value : "0";
    }

    public async Task SearchForProductAsync(string searchTerm)
    {
        await SearchInput.FillAsync(searchTerm);
        // Wait for search to filter results
        await _page.WaitForTimeoutAsync(500);
    }

    public async Task<int> GetVisibleProductCountAsync()
    {
        var cards = await ProductCards.AllAsync();
        int visibleCount = 0;
        foreach (var card in cards)
        {
            if (await card.IsVisibleAsync())
                visibleCount++;
        }
        return visibleCount;
    }

    public async Task<List<string>> GetVisibleProductNamesAsync()
    {
        var names = new List<string>();
        var cards = await ProductCards.AllAsync();
        
        foreach (var card in cards)
        {
            if (await card.IsVisibleAsync())
            {
                var nameElement = card.Locator(".product-name");
                var name = await nameElement.TextContentAsync();
                if (!string.IsNullOrEmpty(name))
                    names.Add(name.Trim());
            }
        }
        
        return names;
    }

    public async Task<bool> AddProductToCartByNameAsync(string productName)
    {
        var cards = await ProductCards.AllAsync();
        
        foreach (var card in cards)
        {
            var nameElement = card.Locator(".product-name");
            var name = await nameElement.TextContentAsync();
            
            if (name?.Trim().Equals(productName, StringComparison.OrdinalIgnoreCase) == true)
            {
                var addButton = card.GetByRole(AriaRole.Button, new() { Name = "In den Warenkorb" });
                await addButton.ClickAsync();
                await _page.WaitForTimeoutAsync(300);
                return true;
            }
        }
        
        return false;
    }

    public async Task<List<ProductInfo>> GetAllProductsAsync()
    {
        var products = new List<ProductInfo>();
        var cards = await ProductCards.AllAsync();
        
        foreach (var card in cards)
        {
            if (await card.IsVisibleAsync())
            {
                var name = await card.Locator(".product-name").TextContentAsync();
                var priceText = await card.Locator(".product-price").TextContentAsync();
                var emoji = await card.Locator(".product-emoji").TextContentAsync();
                
                products.Add(new ProductInfo
                {
                    Name = name?.Trim() ?? "",
                    Price = priceText?.Trim() ?? "",
                    Emoji = emoji?.Trim() ?? ""
                });
            }
        }
        
        return products;
    }

    public async Task ClearSearchAsync()
    {
        await SearchInput.ClearAsync();
        await _page.WaitForTimeoutAsync(500);
    }

    public async Task<string> GetPageTitleAsync()
    {
        return await _page.TitleAsync();
    }

    public async Task<bool> IsLoginButtonVisibleAsync()
    {
        return await LoginButton.IsVisibleAsync();
    }

    public async Task<bool> IsUserLoggedInAsync()
    {
        // If login button text is not "Login", user is logged in
        var loginText = await LoginButton.TextContentAsync();
        return loginText?.Trim() != "Login";
    }

    public async Task<string> GetLoggedInUsernameAsync()
    {
        var loginText = await LoginButton.TextContentAsync();
        return loginText?.Trim() ?? "";
    }
}

public record ProductInfo
{
    public string Name { get; init; } = "";
    public string Price { get; init; } = "";
    public string Emoji { get; init; } = "";
}
