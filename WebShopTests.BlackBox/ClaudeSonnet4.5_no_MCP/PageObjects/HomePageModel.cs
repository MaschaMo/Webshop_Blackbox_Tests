using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45NoMCP.PageObjects;

/// <summary>
/// Page Object Model for the webshop homepage
/// </summary>
public class HomePageModel : BasePage
{
    // Locators
    private const string HeaderSelector = "header, .header, #header, [role='banner']";
    private const string NavigationSelector = "nav, .nav, .navigation, [role='navigation']";
    private const string LogoSelector = "img[alt*='logo' i], .logo, #logo";
    private const string SearchInputSelector = "input[type='search'], input[placeholder*='search' i], #search";
    private const string SearchButtonSelector = "button[type='submit']:has-text('Search'), button:has-text('Search'), .search-button";
    private const string CartIconSelector = "a[href*='cart' i], .cart, #cart, [aria-label*='cart' i]";
    private const string ProductsLinkSelector = "a[href*='product' i], a:has-text('Products'), a:has-text('Shop')";
    private const string CategoriesSelector = ".category, [data-category], .product-category";
    private const string ProductCardSelector = ".product, .product-card, .item, [data-product-id]";
    private const string AddToCartButtonSelector = "button:has-text('Add to Cart'), button:has-text('Add'), .add-to-cart";
    private const string FooterSelector = "footer, .footer, #footer, [role='contentinfo']";
    private const string AllLinksSelector = "a[href]";
    private const string AllButtonsSelector = "button:not([disabled]), input[type='button'], input[type='submit']";
    private const string AllInputsSelector = "input, textarea, select";

    public HomePageModel(IPage page, string? baseUrl = null) 
        : base(page, baseUrl ?? "http://localhost:5253/webshop.html")
    {
    }

    /// <summary>
    /// Discover all interactive elements on the homepage
    /// </summary>
    public async Task<InteractiveElements> DiscoverElementsAsync()
    {
        var elements = new InteractiveElements();

        // Get all links
        var links = await GetAllElementsAsync(AllLinksSelector);
        foreach (var link in links)
        {
            var href = await link.GetAttributeAsync("href");
            var text = await link.TextContentAsync();
            if (!string.IsNullOrWhiteSpace(href))
            {
                elements.Links.Add(new ElementInfo 
                { 
                    Selector = $"a[href='{href}']", 
                    Text = text?.Trim() ?? "", 
                    Href = href 
                });
            }
        }

        // Get all buttons
        var buttons = await GetAllElementsAsync(AllButtonsSelector);
        foreach (var button in buttons)
        {
            var text = await button.TextContentAsync();
            var type = await button.GetAttributeAsync("type");
            elements.Buttons.Add(new ElementInfo 
            { 
                Text = text?.Trim() ?? "", 
                Type = type ?? "button" 
            });
        }

        // Get all input fields
        var inputs = await GetAllElementsAsync(AllInputsSelector);
        foreach (var input in inputs)
        {
            var name = await input.GetAttributeAsync("name");
            var type = await input.GetAttributeAsync("type");
            var placeholder = await input.GetAttributeAsync("placeholder");
            elements.Inputs.Add(new ElementInfo 
            { 
                Name = name ?? "", 
                Type = type ?? "text", 
                Placeholder = placeholder ?? "" 
            });
        }

        return elements;
    }

    /// <summary>
    /// Check if header is visible
    /// </summary>
    public async Task<bool> IsHeaderVisibleAsync()
    {
        return await IsElementVisibleAsync(HeaderSelector);
    }

    /// <summary>
    /// Check if navigation is visible
    /// </summary>
    public async Task<bool> IsNavigationVisibleAsync()
    {
        return await IsElementVisibleAsync(NavigationSelector);
    }

    /// <summary>
    /// Check if search functionality exists
    /// </summary>
    public async Task<bool> HasSearchAsync()
    {
        return await IsElementVisibleAsync(SearchInputSelector);
    }

    /// <summary>
    /// Perform search
    /// </summary>
    public async Task SearchAsync(string searchTerm)
    {
        await FillInputAsync(SearchInputSelector, searchTerm);
        
        // Try to find and click search button, or press Enter
        if (await IsElementVisibleAsync(SearchButtonSelector))
        {
            await ClickElementAsync(SearchButtonSelector);
        }
        else
        {
            await PressKeyAsync(SearchInputSelector, "Enter");
        }
        
        await WaitForNavigationAsync();
    }

    /// <summary>
    /// Click on cart icon
    /// </summary>
    public async Task GoToCartAsync()
    {
        await ClickElementAsync(CartIconSelector);
        await WaitForNavigationAsync();
    }

    /// <summary>
    /// Navigate to products page
    /// </summary>
    public async Task GoToProductsAsync()
    {
        await ClickElementAsync(ProductsLinkSelector);
        await WaitForNavigationAsync();
    }

    /// <summary>
    /// Get all product cards on the page
    /// </summary>
    public async Task<int> GetProductCountAsync()
    {
        var products = await GetAllElementsAsync(ProductCardSelector);
        return products.Count;
    }

    /// <summary>
    /// Click on a specific product by index
    /// </summary>
    public async Task ClickProductAsync(int index)
    {
        var products = await GetAllElementsAsync(ProductCardSelector);
        if (index >= 0 && index < products.Count)
        {
            await products[index].ClickAsync();
            await WaitForNavigationAsync();
        }
    }

    /// <summary>
    /// Get all categories available
    /// </summary>
    public async Task<List<string>> GetCategoriesAsync()
    {
        var categories = new List<string>();
        var elements = await GetAllElementsAsync(CategoriesSelector);
        
        foreach (var element in elements)
        {
            var text = await element.TextContentAsync();
            if (!string.IsNullOrWhiteSpace(text))
            {
                categories.Add(text.Trim());
            }
        }
        
        return categories;
    }

    /// <summary>
    /// Check if footer is present
    /// </summary>
    public async Task<bool> IsFooterVisibleAsync()
    {
        return await IsElementVisibleAsync(FooterSelector);
    }

    /// <summary>
    /// Get all navigation links
    /// </summary>
    public async Task<List<string>> GetNavigationLinksAsync()
    {
        var links = new List<string>();
        var navElements = await Page.QuerySelectorAllAsync($"{NavigationSelector} a");
        
        foreach (var element in navElements)
        {
            var text = await element.TextContentAsync();
            if (!string.IsNullOrWhiteSpace(text))
            {
                links.Add(text.Trim());
            }
        }
        
        return links;
    }

    /// <summary>
    /// Check for accessibility: ARIA labels
    /// </summary>
    public async Task<bool> HasAriaLabelsAsync()
    {
        var elementsWithAria = await Page.QuerySelectorAllAsync("[aria-label], [aria-labelledby]");
        return elementsWithAria.Count > 0;
    }

    /// <summary>
    /// Check for accessibility: Alt texts on images
    /// </summary>
    public async Task<bool> AllImagesHaveAltTextAsync()
    {
        var images = await Page.QuerySelectorAllAsync("img");
        
        foreach (var img in images)
        {
            var alt = await img.GetAttributeAsync("alt");
            if (alt == null)
            {
                return false;
            }
        }
        
        return true;
    }

    /// <summary>
    /// Test keyboard navigation
    /// </summary>
    public async Task<bool> TestKeyboardNavigationAsync()
    {
        // Press Tab to navigate
        await Page.Keyboard.PressAsync("Tab");
        await Task.Delay(500);
        
        // Check if an element has focus
        var focusedElement = await Page.EvaluateAsync<string>(@"
            () => {
                const el = document.activeElement;
                return el ? el.tagName : null;
            }
        ");
        
        return !string.IsNullOrEmpty(focusedElement) && focusedElement != "BODY";
    }
}

/// <summary>
/// Container for discovered interactive elements
/// </summary>
public class InteractiveElements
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
    public string Selector { get; set; } = "";
    public string Text { get; set; } = "";
    public string Href { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Placeholder { get; set; } = "";
}
