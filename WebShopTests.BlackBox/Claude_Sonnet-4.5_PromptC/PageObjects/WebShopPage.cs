using Microsoft.Playwright;

namespace WebShopTests.BlackBox.Claude_Sonnet45_PromptC.PageObjects;

/// <summary>
/// Page object for the WebShop application
/// </summary>
public class WebShopPage : BasePage
{
    // Common selectors
    private const string ProductSelector = "[data-testid='product'], .product, .product-card, [class*='product']";
    private const string AddToCartSelector = "[data-testid='add-to-cart'], button[class*='add-to-cart'], button:has-text('Add to Cart'), button:has-text('In den Warenkorb')";
    private const string CartSelector = "[data-testid='cart'], .cart, #cart, [href*='cart']";
    private const string CheckoutSelector = "[data-testid='checkout'], button:has-text('Checkout'), button:has-text('Zur Kasse'), a:has-text('Checkout')";
    private const string SearchSelector = "[data-testid='search'], input[type='search'], input[placeholder*='Search'], input[placeholder*='Suche']";
    private const string CategorySelector = "[data-testid='category'], .category, nav a, .navigation a";

    public WebShopPage(IPage page, string baseUrl) : base(page, baseUrl)
    {
    }

    /// <summary>
    /// Navigate to the webshop homepage
    /// </summary>
    public async Task NavigateToHomePageAsync()
    {
        await NavigateToAsync(BaseUrl);
    }

    /// <summary>
    /// Search for a product
    /// </summary>
    public async Task SearchForProductAsync(string searchTerm)
    {
        var searchBox = await Page.QuerySelectorAsync(SearchSelector);
        if (searchBox != null)
        {
            await searchBox.FillAsync(searchTerm);
            await searchBox.PressAsync("Enter");
            await WaitForPageLoadAsync();
        }
    }

    /// <summary>
    /// Get all products on the current page
    /// </summary>
    public async Task<IReadOnlyList<IElementHandle>> GetAllProductsAsync()
    {
        try
        {
            return await Page.QuerySelectorAllAsync(ProductSelector);
        }
        catch
        {
            return new List<IElementHandle>().AsReadOnly();
        }
    }

    /// <summary>
    /// Add a product to cart by index
    /// </summary>
    public async Task<bool> AddProductToCartByIndexAsync(int index)
    {
        try
        {
            var products = await GetAllProductsAsync();
            if (index >= products.Count) return false;

            var product = products[index];
            var addToCartButton = await product.QuerySelectorAsync(AddToCartSelector);
            
            if (addToCartButton == null)
            {
                // Try to find add-to-cart button within or near the product
                await product.ClickAsync();
                await Task.Delay(500);
                addToCartButton = await Page.QuerySelectorAsync(AddToCartSelector);
            }

            if (addToCartButton != null && await addToCartButton.IsVisibleAsync())
            {
                await addToCartButton.ClickAsync();
                await Task.Delay(1000); // Wait for cart update
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Navigate to cart
    /// </summary>
    public async Task<bool> NavigateToCartAsync()
    {
        try
        {
            var cartButton = await Page.QuerySelectorAsync(CartSelector);
            if (cartButton != null && await cartButton.IsVisibleAsync())
            {
                await cartButton.ClickAsync();
                await WaitForPageLoadAsync();
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Proceed to checkout
    /// </summary>
    public async Task<bool> ProceedToCheckoutAsync()
    {
        try
        {
            var checkoutButton = await Page.QuerySelectorAsync(CheckoutSelector);
            if (checkoutButton != null && await checkoutButton.IsVisibleAsync())
            {
                await checkoutButton.ClickAsync();
                await WaitForPageLoadAsync();
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Get all navigation links
    /// </summary>
    public async Task<IReadOnlyList<IElementHandle>> GetAllNavigationLinksAsync()
    {
        try
        {
            return await Page.QuerySelectorAllAsync(CategorySelector);
        }
        catch
        {
            return new List<IElementHandle>().AsReadOnly();
        }
    }

    /// <summary>
    /// Fill a form field by label or placeholder
    /// </summary>
    public async Task<bool> FillFormFieldAsync(string labelOrPlaceholder, string value)
    {
        try
        {
            var selectors = new[]
            {
                $"input[placeholder*='{labelOrPlaceholder}' i]",
                $"input[name*='{labelOrPlaceholder}' i]",
                $"input[id*='{labelOrPlaceholder}' i]",
                $"label:has-text('{labelOrPlaceholder}') + input",
                $"label:has-text('{labelOrPlaceholder}') input"
            };

            foreach (var selector in selectors)
            {
                var element = await Page.QuerySelectorAsync(selector);
                if (element != null && await element.IsVisibleAsync())
                {
                    await element.FillAsync(value);
                    return true;
                }
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Get all form validation errors
    /// </summary>
    public async Task<IReadOnlyList<string>> GetValidationErrorsAsync()
    {
        var errorSelectors = new[]
        {
            ".error",
            ".validation-error",
            "[class*='error']",
            ".invalid-feedback",
            "[role='alert']"
        };

        var errors = new List<string>();
        foreach (var selector in errorSelectors)
        {
            var elements = await Page.QuerySelectorAllAsync(selector);
            foreach (var element in elements)
            {
                if (await element.IsVisibleAsync())
                {
                    var text = await element.TextContentAsync();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        errors.Add(text.Trim());
                    }
                }
            }
        }

        return errors.AsReadOnly();
    }

    /// <summary>
    /// Check if cart has items
    /// </summary>
    public async Task<bool> HasCartItemsAsync()
    {
        try
        {
            var cartCountSelectors = new[]
            {
                "[data-testid='cart-count']",
                ".cart-count",
                ".cart-badge",
                "[class*='cart'] [class*='count']",
                "[class*='cart'] [class*='badge']"
            };

            foreach (var selector in cartCountSelectors)
            {
                var element = await Page.QuerySelectorAsync(selector);
                if (element != null && await element.IsVisibleAsync())
                {
                    var text = await element.TextContentAsync();
                    if (int.TryParse(text?.Trim(), out var count) && count > 0)
                    {
                        return true;
                    }
                }
            }

            // Alternative: Check if cart items container exists and has children
            var cartItemsSelectors = new[]
            {
                "[data-testid='cart-items']",
                ".cart-items",
                ".cart-item",
                "[class*='cart-item']"
            };

            foreach (var selector in cartItemsSelectors)
            {
                var items = await Page.QuerySelectorAllAsync(selector);
                if (items.Count > 0)
                {
                    return true;
                }
            }

            return false;
        }
        catch
        {
            return false;
        }
    }
}
