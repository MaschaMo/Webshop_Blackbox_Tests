using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45NoMCP.PageObjects;

/// <summary>
/// Page Object Model for shopping cart
/// </summary>
public class CartPageModel : BasePage
{
    // Locators
    private const string CartItemSelector = ".cart-item, .item, [data-cart-item], tr[data-product-id]";
    private const string RemoveButtonSelector = "button:has-text('Remove'), .remove, .delete, button[aria-label*='remove' i]";
    private const string QuantityInputSelector = "input[type='number'], input[name*='quantity' i], .quantity-input";
    private const string UpdateButtonSelector = "button:has-text('Update'), .update-cart";
    private const string CheckoutButtonSelector = "button:has-text('Checkout'), a:has-text('Checkout'), .checkout-button";
    private const string ContinueShoppingSelector = "a:has-text('Continue Shopping'), button:has-text('Continue Shopping')";
    private const string EmptyCartMessageSelector = ".empty-cart, .no-items, p:has-text('empty'), p:has-text('no items')";
    private const string SubtotalSelector = ".subtotal, [data-subtotal], .cart-subtotal";
    private const string TotalSelector = ".total, [data-total], .cart-total, .grand-total";
    private const string ProductNameSelector = ".product-name, .item-name, h3, h4";
    private const string ProductPriceSelector = ".price, .product-price, .item-price";

    public CartPageModel(IPage page, string? baseUrl = null) 
        : base(page, baseUrl ?? "http://localhost:5253/cart.html")
    {
    }

    /// <summary>
    /// Get number of items in cart
    /// </summary>
    public async Task<int> GetItemCountAsync()
    {
        var items = await GetAllElementsAsync(CartItemSelector);
        return items.Count;
    }

    /// <summary>
    /// Check if cart is empty
    /// </summary>
    public async Task<bool> IsCartEmptyAsync()
    {
        return await IsElementVisibleAsync(EmptyCartMessageSelector) || 
               await GetItemCountAsync() == 0;
    }

    /// <summary>
    /// Remove item from cart by index
    /// </summary>
    public async Task RemoveItemAsync(int index = 0)
    {
        var removeButtons = await GetAllElementsAsync(RemoveButtonSelector);
        if (index >= 0 && index < removeButtons.Count)
        {
            await removeButtons[index].ClickAsync();
            await Task.Delay(1000); // Wait for cart update
        }
    }

    /// <summary>
    /// Update quantity for an item
    /// </summary>
    public async Task UpdateQuantityAsync(int itemIndex, int quantity)
    {
        var quantityInputs = await GetAllElementsAsync(QuantityInputSelector);
        if (itemIndex >= 0 && itemIndex < quantityInputs.Count)
        {
            await quantityInputs[itemIndex].FillAsync(quantity.ToString());
            
            // Try to click update button if it exists
            if (await IsElementVisibleAsync(UpdateButtonSelector))
            {
                await ClickElementAsync(UpdateButtonSelector);
                await Task.Delay(1000);
            }
        }
    }

    /// <summary>
    /// Get cart total
    /// </summary>
    public async Task<string> GetTotalAsync()
    {
        var total = await GetTextContentAsync(TotalSelector);
        return total ?? "0";
    }

    /// <summary>
    /// Get cart subtotal
    /// </summary>
    public async Task<string> GetSubtotalAsync()
    {
        if (await IsElementVisibleAsync(SubtotalSelector))
        {
            var subtotal = await GetTextContentAsync(SubtotalSelector);
            return subtotal ?? "0";
        }
        return "0";
    }

    /// <summary>
    /// Proceed to checkout
    /// </summary>
    public async Task ProceedToCheckoutAsync()
    {
        await ClickElementAsync(CheckoutButtonSelector);
        await WaitForNavigationAsync();
    }

    /// <summary>
    /// Continue shopping
    /// </summary>
    public async Task ContinueShoppingAsync()
    {
        await ClickElementAsync(ContinueShoppingSelector);
        await WaitForNavigationAsync();
    }

    /// <summary>
    /// Get all product names in cart
    /// </summary>
    public async Task<List<string>> GetProductNamesAsync()
    {
        var names = new List<string>();
        var cartItems = await GetAllElementsAsync(CartItemSelector);
        
        foreach (var item in cartItems)
        {
            var nameElement = await item.QuerySelectorAsync(ProductNameSelector);
            if (nameElement != null)
            {
                var text = await nameElement.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    names.Add(text.Trim());
                }
            }
        }
        
        return names;
    }

    /// <summary>
    /// Get all product prices in cart
    /// </summary>
    public async Task<List<string>> GetProductPricesAsync()
    {
        var prices = new List<string>();
        var cartItems = await GetAllElementsAsync(CartItemSelector);
        
        foreach (var item in cartItems)
        {
            var priceElement = await item.QuerySelectorAsync(ProductPriceSelector);
            if (priceElement != null)
            {
                var text = await priceElement.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    prices.Add(text.Trim());
                }
            }
        }
        
        return prices;
    }

    /// <summary>
    /// Clear all items from cart
    /// </summary>
    public async Task ClearCartAsync()
    {
        var itemCount = await GetItemCountAsync();
        
        // Remove items one by one
        for (int i = 0; i < itemCount; i++)
        {
            await RemoveItemAsync(0); // Always remove first item
            await Task.Delay(500);
        }
    }

    /// <summary>
    /// Verify cart item exists
    /// </summary>
    public async Task<bool> ContainsProductAsync(string productName)
    {
        var productNames = await GetProductNamesAsync();
        return productNames.Any(name => 
            name.Contains(productName, StringComparison.OrdinalIgnoreCase));
    }
}
