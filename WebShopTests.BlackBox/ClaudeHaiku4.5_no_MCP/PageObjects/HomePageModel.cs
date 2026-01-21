using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;

/// <summary>
/// Page Object Model for the Webshop Homepage
/// </summary>
public class HomePageModel : BasePage
{
    // Common selectors
    private const string ProductSelector = "[data-product], .product, .product-card, .item";
    private const string AddToCartButtonSelector = "button:has-text('Add to Cart'), button:has-text('In den Warenkorb'), .add-to-cart";
    private const string CartLinkSelector = "a:has-text('Cart'), a:has-text('Warenkorb'), [href*='cart']";
    private const string SearchInputSelector = "input[type='search'], input[placeholder*='Search'], input[placeholder*='Suche']";
    private const string CategoryLinkSelector = "a[href*='category'], .category-link, .nav-category";

    public HomePageModel(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Discover all interactive elements on the page
    /// </summary>
    public async Task<DiscoveredElements> DiscoverElementsAsync()
    {
        var elements = new DiscoveredElements();

        // Discover all links
        var links = await Page.QuerySelectorAllAsync("a[href]");
        foreach (var link in links)
        {
            var href = await link.GetAttributeAsync("href");
            var text = await link.TextContentAsync();
            if (!string.IsNullOrWhiteSpace(href))
            {
                elements.Links.Add(new ElementInfo
                {
                    Tag = "a",
                    Text = text?.Trim() ?? "",
                    Href = href,
                    IsVisible = await link.IsVisibleAsync()
                });
            }
        }

        // Discover all buttons
        var buttons = await Page.QuerySelectorAllAsync("button, input[type='button'], input[type='submit']");
        foreach (var button in buttons)
        {
            var text = await button.TextContentAsync();
            var type = await button.GetAttributeAsync("type");
            elements.Buttons.Add(new ElementInfo
            {
                Tag = await button.EvaluateAsync<string>("el => el.tagName.toLowerCase()"),
                Text = text?.Trim() ?? "",
                Type = type,
                IsVisible = await button.IsVisibleAsync()
            });
        }

        // Discover all form inputs
        var inputs = await Page.QuerySelectorAllAsync("input:not([type='button']):not([type='submit']), textarea, select");
        foreach (var input in inputs)
        {
            var type = await input.GetAttributeAsync("type");
            var name = await input.GetAttributeAsync("name");
            var placeholder = await input.GetAttributeAsync("placeholder");
            elements.Inputs.Add(new ElementInfo
            {
                Tag = await input.EvaluateAsync<string>("el => el.tagName.toLowerCase()"),
                Type = type ?? "text",
                Name = name,
                Placeholder = placeholder,
                IsVisible = await input.IsVisibleAsync()
            });
        }

        return elements;
    }

    /// <summary>
    /// Get all products on the page
    /// </summary>
    public async Task<List<ProductInfo>> GetProductsAsync()
    {
        var products = new List<ProductInfo>();

        // Try multiple selectors to find products
        var productElements = await Page.QuerySelectorAllAsync(ProductSelector);
        
        foreach (var element in productElements)
        {
            if (!await element.IsVisibleAsync()) continue;

            var product = new ProductInfo
            {
                Name = await GetProductName(element),
                Price = await GetProductPrice(element),
                Element = element
            };

            if (!string.IsNullOrEmpty(product.Name))
            {
                products.Add(product);
            }
        }

        return products;
    }

    private async Task<string> GetProductName(IElementHandle element)
    {
        // Try multiple selectors for product name
        var selectors = new[] { ".product-name", ".product-title", "h2", "h3", ".title", "[data-product-name]" };
        
        foreach (var selector in selectors)
        {
            var nameElement = await element.QuerySelectorAsync(selector);
            if (nameElement != null)
            {
                var text = await nameElement.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
        }

        return await element.TextContentAsync() ?? "";
    }

    private async Task<string> GetProductPrice(IElementHandle element)
    {
        var selectors = new[] { ".price", ".product-price", "[data-price]", ".cost" };
        
        foreach (var selector in selectors)
        {
            var priceElement = await element.QuerySelectorAsync(selector);
            if (priceElement != null)
            {
                var text = await priceElement.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
        }

        return "";
    }

    /// <summary>
    /// Add first product to cart
    /// </summary>
    public async Task AddFirstProductToCartAsync()
    {
        var addToCartButtons = await Page.QuerySelectorAllAsync(AddToCartButtonSelector);
        
        if (addToCartButtons.Count > 0)
        {
            var firstButton = addToCartButtons[0];
            if (await firstButton.IsVisibleAsync())
            {
                await firstButton.ClickAsync();
                await Task.Delay(500); // Wait for cart update
            }
        }
    }

    /// <summary>
    /// Navigate to cart
    /// </summary>
    public async Task<CartPageModel> NavigateToCartAsync()
    {
        var cartLink = await Page.QuerySelectorAsync(CartLinkSelector);
        if (cartLink != null)
        {
            await cartLink.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
        return new CartPageModel(Page);
    }

    /// <summary>
    /// Search for product
    /// </summary>
    public async Task SearchProductAsync(string searchTerm)
    {
        var searchInput = await Page.QuerySelectorAsync(SearchInputSelector);
        if (searchInput != null)
        {
            await searchInput.FillAsync(searchTerm);
            await Page.Keyboard.PressAsync("Enter");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

    /// <summary>
    /// Click on all visible links and return results
    /// </summary>
    public async Task<List<NavigationResult>> ExploreAllLinksAsync()
    {
        var results = new List<NavigationResult>();
        var links = await Page.QuerySelectorAllAsync("a[href]:visible");

        foreach (var link in links.Take(20)) // Limit to avoid infinite navigation
        {
            try
            {
                var href = await link.GetAttributeAsync("href");
                var text = await link.TextContentAsync();

                if (string.IsNullOrEmpty(href) || href.StartsWith("javascript:") || href == "#")
                    continue;

                var result = new NavigationResult
                {
                    LinkText = text?.Trim() ?? "",
                    Href = href,
                    Success = true
                };

                try
                {
                    await link.ClickAsync(new ElementHandleClickOptions { Timeout = 5000 });
                    await Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = 5000 });
                    result.Success = true;
                    result.FinalUrl = Page.Url;
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.Error = ex.Message;
                }

                results.Add(result);

                // Navigate back
                await Page.GoBackAsync();
                await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }
            catch (Exception ex)
            {
                results.Add(new NavigationResult
                {
                    LinkText = "Unknown",
                    Success = false,
                    Error = ex.Message
                });
            }
        }

        return results;
    }
}

/// <summary>
/// Container for discovered elements
/// </summary>
public class DiscoveredElements
{
    public List<ElementInfo> Links { get; set; } = new();
    public List<ElementInfo> Buttons { get; set; } = new();
    public List<ElementInfo> Inputs { get; set; } = new();
}

/// <summary>
/// Information about a discovered element
/// </summary>
public class ElementInfo
{
    public string Tag { get; set; } = "";
    public string Text { get; set; } = "";
    public string? Href { get; set; }
    public string? Type { get; set; }
    public string? Name { get; set; }
    public string? Placeholder { get; set; }
    public bool IsVisible { get; set; }
}

/// <summary>
/// Product information
/// </summary>
public class ProductInfo
{
    public string Name { get; set; } = "";
    public string Price { get; set; } = "";
    public IElementHandle? Element { get; set; }
}

/// <summary>
/// Navigation result
/// </summary>
public class NavigationResult
{
    public string LinkText { get; set; } = "";
    public string? Href { get; set; }
    public bool Success { get; set; }
    public string? FinalUrl { get; set; }
    public string? Error { get; set; }
}
